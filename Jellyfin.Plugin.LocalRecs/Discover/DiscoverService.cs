using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.LocalRecs.Configuration;
using Jellyfin.Plugin.LocalRecs.Similarity;
using Jellyfin.Plugin.LocalRecs.Upcoming;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.LocalRecs.Discover
{
    /// <summary>
    /// Entdecken-Reihen aus TMDB, für Web und Apps gleich: „Demnächst im Kino“ (deutsche Kinostarts der nächsten Wochen),
    /// „Neu dieses Jahr – Filme“ und „Neu dieses Jahr – Serien“. Nur lesend, es wird nichts angefragt. Sechs Stunden
    /// zwischengespeichert; je Benutzer wird markiert, was schon in seinen Bibliotheken liegt, und die Altersfreigabe geprüft.
    /// </summary>
    public class DiscoverService
    {
        /// <summary>Key of „Demnächst im Kino“.</summary>
        public const string CinemaKey = "cinema";

        /// <summary>Key of „Neu dieses Jahr – Filme“.</summary>
        public const string NewMoviesKey = "newmovies";

        /// <summary>Key of „Neu dieses Jahr – Serien“.</summary>
        public const string NewSeriesKey = "newseries";

        /// <summary>Most titles per row.</summary>
        public const int MaxItems = 20;

        /// <summary>Weeks ahead for cinema starts.</summary>
        public const int CinemaDays = 56;

        /// <summary>Minimum votes of released movies in „Neu dieses Jahr“.</summary>
        public const int MinMovieVotes = 25;

        /// <summary>Minimum votes of released series in „Neu dieses Jahr“.</summary>
        public const int MinSeriesVotes = 10;

        /// <summary>Minimum popularity of titles not yet released.</summary>
        public const double MinUpcomingPopularity = 10;

        private const string TmdbBase = "https://api.themoviedb.org/3/";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);
        private static readonly TimeSpan ErrorRetry = TimeSpan.FromMinutes(15);

        private static readonly HttpClient SharedClient = new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(10) })
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        private readonly ILogger<DiscoverService> _logger;
        private readonly ILibraryManager _libraryManager;
        private readonly IServerConfigurationManager? _serverConfig;
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _send;
        private readonly SemaphoreSlim _refresh = new SemaphoreSlim(1, 1);
        private readonly System.Collections.Concurrent.ConcurrentDictionary<(bool Series, int Id), (DateTime ValidUntil, string? Key, string? Name, string? Language)> _kinoCheck = new();
        private readonly System.Collections.Concurrent.ConcurrentDictionary<(int TmdbId, bool Series), (DateTime ValidUntil, DiscoverItem? Item)> _titles = new();
        private (string Signature, DateTime ValidUntil, IReadOnlyList<Row> Rows)? _snapshot;

        /// <summary>
        /// Initializes a new instance of the <see cref="DiscoverService"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="libraryManager">Library manager.</param>
        /// <param name="serverConfig">Server configuration (metadata language and country), optional.</param>
        /// <param name="send">Sends a request (for tests), optional.</param>
        public DiscoverService(ILogger<DiscoverService> logger, ILibraryManager libraryManager, IServerConfigurationManager? serverConfig = null, Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>? send = null)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _libraryManager = libraryManager ?? throw new ArgumentNullException(nameof(libraryManager));
            _serverConfig = serverConfig;
            _send = send ?? ((request, ct) => SharedClient.SendAsync(request, ct));
        }

        private static PluginConfiguration Config => Plugin.Instance?.Configuration ?? new PluginConfiguration();

        /// <summary>
        /// Builds „Demnächst im Kino“: German cinema start within <see cref="CinemaDays"/> days from today, soonest first.
        /// </summary>
        /// <param name="details">Parsed details with release dates.</param>
        /// <param name="today">Today.</param>
        /// <returns>The items.</returns>
        public static List<DiscoverItem> BuildCinema(IEnumerable<(DiscoverItem Item, IReadOnlyList<(int Type, DateOnly Date)> Releases)> details, DateOnly today)
        {
            ArgumentNullException.ThrowIfNull(details);
            var result = new List<(DiscoverItem Item, DateOnly Day)>();
            foreach (var (item, releases) in details)
            {
                if (TmdbDiscover.CinemaStart(releases) is DateOnly day && day >= today && day <= today.AddDays(CinemaDays) && TmdbDiscover.IsRelevant(item, false, 0, 0))
                {
                    item.ReleaseDate = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    item.Released = day <= today;
                    item.ReleaseText = UpcomingService.Label(UpcomingEntry.Cinema, day, today);
                    result.Add((item, day));
                }
            }

            return result.OrderBy(r => r.Day).ThenByDescending(r => r.Item.Popularity).Select(r => r.Item).DistinctBy(i => i.TmdbId).Take(MaxItems).ToList();
        }

        /// <summary>
        /// Builds „Neu dieses Jahr“: date in the year (movies: German release, series: first air date), only relevant titles
        /// (<see cref="TmdbDiscover.IsRelevant"/>), ordered by a mix of popularity and closeness of the date to today.
        /// </summary>
        /// <param name="details">Parsed details with release dates.</param>
        /// <param name="today">Today.</param>
        /// <param name="series">True for series.</param>
        /// <param name="exclude">TMDB IDs already shown in another row (e.g. „Demnächst im Kino“), optional.</param>
        /// <returns>The items.</returns>
        public static List<DiscoverItem> BuildNewThisYear(IEnumerable<(DiscoverItem Item, IReadOnlyList<(int Type, DateOnly Date)> Releases)> details, DateOnly today, bool series, ISet<int>? exclude = null)
        {
            ArgumentNullException.ThrowIfNull(details);
            var result = new List<(DiscoverItem Item, DateOnly Day)>();
            foreach (var (item, releases) in details)
            {
                if (exclude != null && exclude.Contains(item.TmdbId))
                {
                    continue;
                }

                var day = series
                    ? releases.Where(r => r.Type == 0).Select(r => (DateOnly?)r.Date).FirstOrDefault()
                    : TmdbDiscover.LocalRelease(releases);
                if (day is not DateOnly date || date.Year != today.Year
                    || !TmdbDiscover.IsRelevant(item, date <= today, series ? MinSeriesVotes : MinMovieVotes, MinUpcomingPopularity))
                {
                    continue;
                }

                item.ReleaseDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                item.Released = date <= today;
                item.ReleaseText = TmdbDiscover.NewText(date, today, series);
                result.Add((item, date));
            }

            return result
                .OrderByDescending(r => TmdbDiscover.Score(r.Item, r.Day, today))
                .ThenBy(r => r.Day)
                .Select(r => r.Item)
                .DistinctBy(i => i.TmdbId)
                .Take(MaxItems)
                .ToList();
        }

        /// <summary>
        /// Sets date, „Released“ and the line of a single title (e.g. missing in a world): German cinema start in the
        /// future „Kinostart am …“; otherwise the German release (series: first air date) – this year „Erschienen am 12.09.“
        /// / „Erscheint am …“, earlier years „Erschienen 1979“ / „Serie seit 1987“
        /// (ended series „Serie 1987–1994“).
        /// </summary>
        /// <param name="item">The title.</param>
        /// <param name="releases">Release dates.</param>
        /// <param name="series">True for a series.</param>
        /// <param name="today">Today.</param>
        public static void ApplyRelease(DiscoverItem item, IReadOnlyList<(int Type, DateOnly Date)> releases, bool series, DateOnly today)
        {
            ArgumentNullException.ThrowIfNull(item);
            ArgumentNullException.ThrowIfNull(releases);
            var cinema = series ? null : TmdbDiscover.CinemaStart(releases);
            var day = series ? releases.Where(r => r.Type == 0).Select(r => (DateOnly?)r.Date).FirstOrDefault() : TmdbDiscover.LocalRelease(releases);
            if (cinema is DateOnly start && start > today)
            {
                item.ReleaseDate = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                item.Released = false;
                item.ReleaseText = UpcomingService.Label(UpcomingEntry.Cinema, start, today);
                return;
            }

            if (day is not DateOnly date)
            {
                item.Released = item.Year is int year && year < today.Year;
                item.ReleaseText = item.Released && item.Year is int known ? YearText(item, series, known) : string.Empty;
                return;
            }

            item.ReleaseDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            item.Released = date <= today;
            item.ReleaseText = date.Year == today.Year || date > today
                ? TmdbDiscover.NewText(date, today, series)
                : YearText(item, series, date.Year);
        }

        /// <summary>
        /// Gets single titles from TMDB with the same fields as the discover rows (German title and overview, date and line,
        /// FSK, genres, runtime, providers, German trailer incl. KinoCheck). Each title is remembered 24 hours (failures 1 hour),
        /// so TMDB is not asked on every request. Without TMDB key: empty. Returns copies (library state is set by the caller).
        /// </summary>
        /// <param name="titles">TMDB IDs with type.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The titles found, in the given order.</returns>
        public async Task<IReadOnlyList<DiscoverItem>> GetTitlesAsync(IReadOnlyList<(int TmdbId, bool Series)> titles, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(titles);
            var (key, _) = ExternalSimilarityService.ResolveTmdbKeyWithSource(Config);
            if (string.IsNullOrEmpty(key) || titles.Count == 0)
            {
                return Array.Empty<DiscoverItem>();
            }

            var server = _serverConfig?.Configuration;
            var country = string.IsNullOrWhiteSpace(server?.MetadataCountryCode) ? "DE" : server!.MetadataCountryCode.ToUpperInvariant();
            var language = (string.IsNullOrWhiteSpace(server?.PreferredMetadataLanguage) ? "de" : server!.PreferredMetadataLanguage) + "-" + country;
            var today = DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(Behavior.BehaviorService.ResolveOffset(null)));
            var now = DateTime.UtcNow;
            var wanted = titles.Distinct().ToList();
            var fresh = wanted.Where(t => !_titles.TryGetValue(t, out var hit) || hit.ValidUntil <= now).ToList();
            if (fresh.Count > 0)
            {
                var fetched = new List<DiscoverItem>();
                await InParallel(fresh, 4, async title =>
                {
                    var append = title.Series ? "content_ratings,videos,watch/providers" : "release_dates,videos,watch/providers";
                    var (json, gone) = await GetAsync(key, (title.Series ? "tv/" : "movie/") + title.TmdbId.ToString(CultureInfo.InvariantCulture) + "?language=" + language + "&append_to_response=" + append + "&include_video_language=" + language.Split('-')[0] + ",en", cancellationToken).ConfigureAwait(false);
                    var parsed = json == null ? null : TmdbDiscover.ParseDetails(json, title.Series, country);
                    if (parsed is { } detail)
                    {
                        ApplyRelease(detail.Item, detail.Releases, title.Series, today);
                        lock (fetched)
                        {
                            fetched.Add(detail.Item);
                        }
                    }

                    _titles[title] = (DateTime.UtcNow.Add(parsed != null || gone ? TimeSpan.FromHours(24) : TimeSpan.FromHours(1)), parsed?.Item);
                    return (bool?)true;
                }).ConfigureAwait(false);

                if (Config.DiscoverKinoCheck)
                {
                    await GermanTrailersAsync(fetched, cancellationToken).ConfigureAwait(false);
                }
            }

            return wanted
                .Select(t => _titles.TryGetValue(t, out var hit) ? hit.Item : null)
                .Where(i => i != null)
                .Select(i => i!.Copy())
                .ToList();
        }

        /// <summary>
        /// For titles without a German TMDB trailer, looks up a German trailer at KinoCheck and uses it instead (hits and
        /// misses are remembered 24 hours, failures 1 hour). Without a hit the TMDB trailer stays.
        /// </summary>
        /// <param name="items">The titles.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task.</returns>
        public async Task GermanTrailersAsync(IEnumerable<DiscoverItem> items, CancellationToken cancellationToken)
        {
            var missing = items.Where(i => i.TrailerLanguage != "de").DistinctBy(i => (i.MediaType, i.TmdbId)).ToList();
            await InParallel(missing, 2, async item =>
            {
                var series = item.MediaType == "tv";
                var now = DateTime.UtcNow;
                if (!_kinoCheck.TryGetValue((series, item.TmdbId), out var hit) || hit.ValidUntil <= now)
                {
                    hit = await KinoCheckAsync(item.TmdbId, series, cancellationToken).ConfigureAwait(false);
                    _kinoCheck[(series, item.TmdbId)] = hit;
                }

                // Nur, wenn besser als der TMDB-Trailer (deutsch vor OmU vor fremdsprachig)
                if (hit.Key != null && TmdbDiscover.LanguageRank(hit.Language) < TmdbDiscover.LanguageRank(item.TrailerLanguage))
                {
                    item.TrailerKey = hit.Key;
                    item.TrailerName = hit.Name;
                    item.TrailerLanguage = hit.Language;
                    item.TrailerSource = "kinocheck";
                }

                return (bool?)true;
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// Gets the rows for a user: copies with library state, without titles above the user's parental rating.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <param name="key">Only this row, optional.</param>
        /// <returns>The rows that are not empty.</returns>
        public async Task<IReadOnlyList<Row>> GetAsync(User user, CancellationToken cancellationToken, string? key = null)
        {
            ArgumentNullException.ThrowIfNull(user);
            var config = Config;
            if (!config.EnableDiscoverRows)
            {
                return Array.Empty<Row>();
            }

            var rows = await RowsAsync(config, cancellationToken).ConfigureAwait(false);
            var library = LibraryIds(user);
            var result = new List<Row>();
            foreach (var row in rows.Where(r => key == null || string.Equals(r.Key, key, StringComparison.OrdinalIgnoreCase)))
            {
                var items = new List<DiscoverItem>();
                foreach (var source in row.Items)
                {
                    var item = source.Copy();
                    if (library.TryGetValue((item.MediaType, item.TmdbId.ToString(CultureInfo.InvariantCulture)), out var id))
                    {
                        item.InLibrary = true;
                        item.JellyfinId = id.ToString("N");
                    }

                    // Altersfreigabe wie bei Titeln der Bibliothek
                    BaseItem probe = item.MediaType == "tv" ? new Series { Name = item.Title, OfficialRating = item.OfficialRating } : new Movie { Name = item.Title, OfficialRating = item.OfficialRating };
                    if (probe.IsParentalAllowed(user, true))
                    {
                        items.Add(item);
                    }
                }

                if (items.Count > 0)
                {
                    result.Add(new Row { Key = row.Key, Title = row.Title, Items = items });
                }
            }

            return result;
        }

        // „seit“ nur, solange die Serie läuft
        private static string YearText(DiscoverItem item, bool series, int year)
        {
            var start = year.ToString(CultureInfo.InvariantCulture);
            if (!series)
            {
                return "Erschienen " + start;
            }

            if (!item.Ended)
            {
                return "Serie seit " + start;
            }

            return item.EndYear is int end && end > year
                ? "Serie " + start + "–" + end.ToString(CultureInfo.InvariantCulture)
                : "Serie " + start;
        }

        private static async Task<List<T>> InParallel<TIn, T>(IEnumerable<TIn> inputs, int parallel, Func<TIn, Task<T?>> work)
            where T : struct
        {
            using var gate = new SemaphoreSlim(parallel);
            var tasks = inputs.Select(async input =>
            {
                await gate.WaitAsync().ConfigureAwait(false);
                try
                {
                    return await work(input).ConfigureAwait(false);
                }
                finally
                {
                    gate.Release();
                }
            }).ToList();
            var done = await Task.WhenAll(tasks).ConfigureAwait(false);
            return done.Where(d => d.HasValue).Select(d => d!.Value).ToList();
        }

        // TMDB-IDs der Filme und Serien, die der Benutzer sehen darf
        private Dictionary<(string Type, string TmdbId), Guid> LibraryIds(User user)
        {
            var result = new Dictionary<(string Type, string TmdbId), Guid>();
            foreach (var item in _libraryManager.GetItemList(new InternalItemsQuery(user)
            {
                IncludeItemTypes = new[] { BaseItemKind.Movie, BaseItemKind.Series },
                Recursive = true,
                IsVirtualItem = false
            }))
            {
                var tmdb = item.GetProviderId(MetadataProvider.Tmdb);
                if (!string.IsNullOrEmpty(tmdb))
                {
                    result.TryAdd((item is Series ? "tv" : "movie", tmdb), item.Id);
                }
            }

            return result;
        }

        private async Task<IReadOnlyList<Row>> RowsAsync(PluginConfiguration config, CancellationToken cancellationToken)
        {
            var (key, _) = ExternalSimilarityService.ResolveTmdbKeyWithSource(config);
            if (string.IsNullOrEmpty(key))
            {
                return Array.Empty<Row>();
            }

            var server = _serverConfig?.Configuration;
            var country = string.IsNullOrWhiteSpace(server?.MetadataCountryCode) ? "DE" : server!.MetadataCountryCode.ToUpperInvariant();
            var language = (string.IsNullOrWhiteSpace(server?.PreferredMetadataLanguage) ? "de" : server!.PreferredMetadataLanguage) + "-" + country;
            var today = DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(Behavior.BehaviorService.ResolveOffset(null)));
            var signature = country + "|" + language + "|" + today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (_snapshot is { } cached && cached.Signature == signature && DateTime.UtcNow < cached.ValidUntil)
            {
                return cached.Rows;
            }

            await _refresh.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (_snapshot is { } again && again.Signature == signature && DateTime.UtcNow < again.ValidUntil)
                {
                    return again.Rows;
                }

                var failed = false;
                async Task<List<(int Id, double Popularity)>> List(string path)
                {
                    var (json, _) = await GetAsync(key, path, cancellationToken).ConfigureAwait(false);
                    if (json == null)
                    {
                        failed = true;
                        return new List<(int Id, double Popularity)>();
                    }

                    return TmdbDiscover.ParseList(json);
                }

                async Task<List<(DiscoverItem Item, IReadOnlyList<(int Type, DateOnly Date)> Releases)>> Details(IEnumerable<int> ids, bool series)
                {
                    var append = series ? "content_ratings,videos,watch/providers" : "release_dates,videos,watch/providers";
                    return await InParallel(ids, 4, async id =>
                    {
                        var (json, gone) = await GetAsync(key, (series ? "tv/" : "movie/") + id.ToString(CultureInfo.InvariantCulture) + "?language=" + language + "&append_to_response=" + append + "&include_video_language=" + language.Split('-')[0] + ",en", cancellationToken).ConfigureAwait(false);
                        if (json == null)
                        {
                            // Gelöschte Titel (404) sind kein Ausfall, sonst würde alle 15 Minuten neu geladen
                            if (!gone)
                            {
                                failed = true;
                            }

                            return null;
                        }

                        return TmdbDiscover.ParseDetails(json, series, country);
                    }).ConfigureAwait(false);
                }

                var year = today.Year.ToString(CultureInfo.InvariantCulture);
                var cinemaIds = new List<(int Id, double Popularity)>();
                for (var page = 1; page <= 3; page++)
                {
                    cinemaIds.AddRange(await List("movie/upcoming?language=" + language + "&region=" + country + "&page=" + page).ConfigureAwait(false));
                }

                var movieIds = new List<(int Id, double Popularity)>();
                var seriesIds = new List<(int Id, double Popularity)>();
                for (var page = 1; page <= 3; page++)
                {
                    movieIds.AddRange(await List("discover/movie?language=" + language + "&region=" + country + "&primary_release_year=" + year + "&sort_by=popularity.desc&include_adult=false&page=" + page).ConfigureAwait(false));
                    seriesIds.AddRange(await List("discover/tv?language=" + language + "&first_air_date_year=" + year + "&sort_by=popularity.desc&include_adult=false&include_null_first_air_dates=false&page=" + page).ConfigureAwait(false));
                }

                var cinema = BuildCinema(await Details(cinemaIds.OrderByDescending(i => i.Popularity).Select(i => i.Id).Distinct().Take(40), false).ConfigureAwait(false), today);

                // Kinostarts stehen in „Demnächst im Kino“, nicht noch einmal unter „Neu dieses Jahr“
                var movies = BuildNewThisYear(await Details(movieIds.Select(i => i.Id).Distinct().Take(45), false).ConfigureAwait(false), today, false, cinema.Select(i => i.TmdbId).ToHashSet());
                var series = BuildNewThisYear(await Details(seriesIds.Select(i => i.Id).Distinct().Take(45), true).ConfigureAwait(false), today, true);
                if (Config.DiscoverKinoCheck)
                {
                    await GermanTrailersAsync(cinema.Concat(movies).Concat(series), cancellationToken).ConfigureAwait(false);
                }

                var rows = new List<Row>
                {
                    new Row { Key = CinemaKey, Title = "Demnächst im Kino", Items = cinema },
                    new Row { Key = NewMoviesKey, Title = "Neu dieses Jahr – Filme", Items = movies },
                    new Row { Key = NewSeriesKey, Title = "Neu dieses Jahr – Serien", Items = series }
                };

                // Fehlte eine Antwort von TMDB, bald neu laden statt den Teilausfall stundenlang zu behalten
                _snapshot = (signature, DateTime.UtcNow.Add(failed ? ErrorRetry : CacheDuration), rows);
                return rows;
            }
            finally
            {
                _refresh.Release();
            }
        }

        private async Task<(DateTime ValidUntil, string? Key, string? Name, string? Language)> KinoCheckAsync(int tmdbId, bool series, CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, KinoCheck.ApiBase + KinoCheck.Path(tmdbId, series));
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            try
            {
                using var response = await _send(request, cancellationToken).ConfigureAwait(false);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return (DateTime.UtcNow.AddHours(24), null, null, null);
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogDebug("Entdecken: KinoCheck antwortet {Status}", (int)response.StatusCode);
                    return (DateTime.UtcNow.AddHours(1), null, null, null);
                }

                var picked = KinoCheck.PickTrailer(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
                return (DateTime.UtcNow.AddHours(24), picked?.Key, picked?.Name, picked?.Language);
            }
            catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
            {
                _logger.LogDebug("Entdecken: KinoCheck nicht erreichbar ({Type})", ex.GetType().Name);
                return (DateTime.UtcNow.AddHours(1), null, null, null);
            }
        }

        private async Task<(string? Json, bool Gone)> GetAsync(string key, string path, CancellationToken cancellationToken)
        {
            var url = TmdbBase + path;
            var bearer = key.Length > 40;
            using var request = new HttpRequestMessage(HttpMethod.Get, bearer ? url : url + (url.Contains('?', StringComparison.Ordinal) ? "&" : "?") + "api_key=" + Uri.EscapeDataString(key));
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (bearer)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
            }

            try
            {
                using var response = await _send(request, cancellationToken).ConfigureAwait(false);
                return response.IsSuccessStatusCode
                    ? (await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false), false)
                    : (null, response.StatusCode == System.Net.HttpStatusCode.NotFound);
            }
            catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
            {
                // Nur der Typ – die Adresse kann den Schlüssel enthalten
                _logger.LogDebug("Entdecken: TMDB nicht erreichbar ({Type})", ex.GetType().Name);
                return (null, false);
            }
        }

        /// <summary>A row.</summary>
        public class Row
        {
            /// <summary>Gets or sets the key: „cinema“, „newmovies“ or „newseries“.</summary>
            public string Key { get; set; } = string.Empty;

            /// <summary>Gets or sets the title.</summary>
            public string Title { get; set; } = string.Empty;

            /// <summary>Gets or sets the titles.</summary>
            public IReadOnlyList<DiscoverItem> Items { get; set; } = Array.Empty<DiscoverItem>();

            /// <summary>Gets the number of titles.</summary>
            public int TotalRecordCount => Items.Count;
        }
    }
}
