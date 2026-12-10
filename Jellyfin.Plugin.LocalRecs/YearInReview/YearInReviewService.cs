using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.LocalRecs.Behavior;
using Jellyfin.Plugin.LocalRecs.Services;
using Jellyfin.Plugin.LocalRecs.Upcoming;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.LocalRecs.YearInReview
{
    /// <summary>
    /// „Dein Kinojahr“: sammelt die Wiedergaben eines Benutzers in einem Jahr und lässt sie von
    /// <see cref="YearInReviewCalculator"/> auswerten. Quelle ist das Abspiel-Journal, wo es Einträge gibt, sonst die
    /// Näherung aus Jellyfins „gesehen“ und „zuletzt gesehen“ (jeder Titel einmal mit seiner Laufzeit). Titel kommen nur
    /// über Jellyfins Benutzerabfragen hinein – also nur, was das Profil sehen darf.
    /// </summary>
    public class YearInReviewService
    {
        /// <summary>Main actors per title that count.</summary>
        public const int MaxActorsPerTitle = 10;

        /// <summary>Titles marked as watched in the same minute above which the minute counts as marked by hand.</summary>
        public const int MaxPerMinute = 3;

        private const int PageSize = 500;
        private const int MaxPages = 60;
        private const int MaxCached = 200;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

        private readonly ILibraryManager _libraryManager;
        private readonly IUserDataManager _userDataManager;
        private readonly PlayJournal _journal;
        private readonly BehaviorStore? _behavior;
        private readonly PlayJournalService? _journalService;
        private readonly ILogger<YearInReviewService> _logger;
        private readonly ConcurrentDictionary<(Guid UserId, int Year, long From), (DateTime Created, YearInReviewResult Result)> _cache = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="YearInReviewService"/> class.
        /// </summary>
        /// <param name="libraryManager">Library manager.</param>
        /// <param name="userDataManager">User data manager.</param>
        /// <param name="journal">Play journal.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="behavior">Per-user switch for noting behavior, optional.</param>
        /// <param name="journalService">Writes the journal (asked to write down ended sessions first), optional.</param>
        public YearInReviewService(
            ILibraryManager libraryManager,
            IUserDataManager userDataManager,
            PlayJournal journal,
            ILogger<YearInReviewService> logger,
            BehaviorStore? behavior = null,
            PlayJournalService? journalService = null)
        {
            _libraryManager = libraryManager ?? throw new ArgumentNullException(nameof(libraryManager));
            _userDataManager = userDataManager ?? throw new ArgumentNullException(nameof(userDataManager));
            _journal = journal ?? throw new ArgumentNullException(nameof(journal));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _behavior = behavior;
            _journalService = journalService;
        }

        /// <summary>
        /// Gets the year a request without <c>year</c> means: the current one, in January the one before.
        /// </summary>
        /// <param name="localNow">Now in the user's local time.</param>
        /// <returns>The year.</returns>
        public static int DefaultYear(DateTime localNow) => localNow.Month == 1 ? localNow.Year - 1 : localNow.Year;

        /// <summary>
        /// Says where the numbers of a year come from.
        /// </summary>
        /// <param name="journalPlays">Number of plays of the year taken from the journal.</param>
        /// <param name="journalSince">Since when the journal is written (UTC), or null.</param>
        /// <param name="yearStartUtc">Start of the year (UTC).</param>
        /// <returns><c>lastPlayed</c>, <c>mixed</c> or <c>journal</c>.</returns>
        public static string Basis(int journalPlays, DateTime? journalSince, DateTime yearStartUtc)
        {
            if (journalPlays <= 0 || journalSince == null)
            {
                return YearInReviewResult.BasisLastPlayed;
            }

            return journalSince.Value <= yearStartUtc ? YearInReviewResult.BasisJournal : YearInReviewResult.BasisMixed;
        }

        /// <summary>
        /// Gets the minutes in which more than <see cref="MaxPerMinute"/> titles were marked as watched – nobody watches
        /// that fast, so they were marked by hand (Jellyfin sets the date of the last play to the time of marking).
        /// </summary>
        /// <param name="lastPlayed">Dates of the last play.</param>
        /// <returns>The minutes (date truncated to the minute).</returns>
        public static HashSet<DateTime> MarkedMinutes(IEnumerable<DateTime> lastPlayed) =>
            lastPlayed.GroupBy(Minute).Where(g => g.Count() > MaxPerMinute).Select(g => g.Key).ToHashSet();

        /// <summary>
        /// Gets the review of a year for a user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="year">The year, or null for <see cref="DefaultYear"/>.</param>
        /// <param name="utcOffsetMinutes">Offset of the app's time zone, optional.</param>
        /// <param name="timeZone">IANA time zone of the app, optional.</param>
        /// <returns>The review.</returns>
        public YearInReviewResult Get(User user, int? year, int? utcOffsetMinutes = null, string? timeZone = null)
        {
            ArgumentNullException.ThrowIfNull(user);
            var now = DateTime.UtcNow;
            var clock = LocalClock.Create(timeZone, utcOffsetMinutes, (int)TimeZoneInfo.Local.GetUtcOffset(now).TotalMinutes);
            var localNow = clock.ToLocal(now);
            var wanted = year ?? DefaultYear(localNow);
            if (wanted < 2000 || wanted > localNow.Year)
            {
                return new YearInReviewResult { Year = wanted };
            }

            var from = clock.StartOfDayUtc(new DateOnly(wanted, 1, 1));
            var to = clock.StartOfDayUtc(new DateOnly(wanted + 1, 1, 1));
            var key = (user.Id, wanted, from.Ticks);
            if (_cache.TryGetValue(key, out var cached) && now - cached.Created < CacheDuration)
            {
                return cached.Result;
            }

            var result = Compute(user, wanted, from, to, clock);
            if (_cache.Count >= MaxCached)
            {
                _cache.Clear();
            }

            _cache[key] = (now, result);
            return result;
        }

        /// <summary>
        /// Forgets the computed reviews of a user (after the journal was deleted).
        /// </summary>
        /// <param name="userId">The user.</param>
        public void Forget(Guid userId)
        {
            foreach (var key in _cache.Keys.Where(k => k.UserId == userId).ToList())
            {
                _cache.TryRemove(key, out _);
            }
        }

        private static DateTime Minute(DateTime at) => new(at.Ticks - (at.Ticks % TimeSpan.TicksPerMinute), at.Kind);

        private static double RuntimeMinutes(BaseItem item) => item.RunTimeTicks is > 0 ? TimeSpan.FromTicks(item.RunTimeTicks.Value).TotalMinutes : 0;

        private YearInReviewResult Compute(User user, int year, DateTime from, DateTime to, LocalClock clock)
        {
            var journalOn = _behavior?.IsEnabled(user.Id) != false;
            var plays = new List<(BaseItem Item, DateTime At, double Minutes, bool Watched)>();

            // 1. Journal: echte Wiedergaben mit gelaufener Zeit. Nur Titel, die der Benutzer (noch) sehen darf
            _journalService?.Flush();
            var journalItems = new HashSet<Guid>();
            var completedInJournal = new HashSet<Guid>();
            foreach (var entry in journalOn ? _journal.Get(user.Id, from, to) : Array.Empty<PlayJournal.Entry>())
            {
                var item = _libraryManager.GetItemById(entry.ItemId);
                if ((item is not Movie && item is not Episode) || !item.IsVisibleStandalone(user))
                {
                    continue;
                }

                // Zu Ende gesehen, aber Dauer unbekannt (Anfang nicht mitbekommen): Laufzeit des Titels
                var minutes = entry.Completed && entry.Seconds < PlayJournalTracker.MinSeconds ? RuntimeMinutes(item) : entry.Seconds / 60.0;
                plays.Add((item, entry.At, minutes, entry.Completed));
                journalItems.Add(item.Id);
                if (entry.Completed)
                {
                    completedInJournal.Add(item.Id);
                }
            }

            var journalPlays = plays.Count;

            // 2. Näherung für alles ohne Journal-Eintrag: in Jellyfin „gesehen“ und zuletzt im Jahr gespielt. Massenhaft
            // in derselben Minute markierte Titel wurden von Hand gesetzt und zählen nicht
            var played = PlayedInPeriod(user, from, to).ToList();
            var marked = MarkedMinutes(played.Select(p => p.LastPlayed));
            var skipped = 0;
            foreach (var (item, lastPlayed) in played)
            {
                if (marked.Contains(Minute(lastPlayed)))
                {
                    skipped += journalItems.Contains(item.Id) ? 0 : 1;
                }
                else if (!journalItems.Contains(item.Id))
                {
                    plays.Add((item, lastPlayed, RuntimeMinutes(item), true));
                }
                else if (completedInJournal.Add(item.Id))
                {
                    // Im Journal nur angefangen, in Jellyfin aber gesehen (z. B. von Hand markiert): zählt als gesehen
                    var index = plays.FindLastIndex(p => p.Item.Id == item.Id);
                    plays[index] = (plays[index].Item, plays[index].At, plays[index].Minutes, true);
                }
            }

            var result = YearInReviewCalculator.Compute(year, ToYearPlays(user, plays, clock));
            var since = journalOn ? _journal.Since : null;
            result.Basis = Basis(journalPlays, since, from);
            result.MarkedByHand = skipped > 0 ? skipped : null;
            result.JournalSince = since == null ? null : clock.ToLocal(since.Value).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return result;
        }

        // Gesehene Filme und Folgen, deren letzte Wiedergabe im Zeitraum liegt. Jellyfin sortiert nach dem Datum der letzten
        // Wiedergabe, deshalb reicht es, von vorne zu blättern, bis eine ganze Seite älter ist
        private IEnumerable<(BaseItem Item, DateTime LastPlayed)> PlayedInPeriod(User user, DateTime from, DateTime to)
        {
            for (var page = 0; page < MaxPages; page++)
            {
                var items = _libraryManager.GetItemList(new InternalItemsQuery(user)
                {
                    IncludeItemTypes = new[] { BaseItemKind.Movie, BaseItemKind.Episode },
                    IsPlayed = true,
                    IsVirtualItem = false,
                    Recursive = true,
                    OrderBy = new[] { (ItemSortBy.DatePlayed, Jellyfin.Database.Implementations.Enums.SortOrder.Descending) },
                    StartIndex = page * PageSize,
                    Limit = PageSize
                });
                if (items == null || items.Count == 0)
                {
                    yield break;
                }

                var lookup = UserDataLookup.Load(_userDataManager, user, items);
                var anyRecent = false;
                foreach (var item in items)
                {
                    var data = lookup.Get(item);
                    if (data?.Played != true || data.LastPlayedDate is not DateTime lastPlayed)
                    {
                        continue;
                    }

                    var utc = lastPlayed.Kind == DateTimeKind.Local ? lastPlayed.ToUniversalTime() : DateTime.SpecifyKind(lastPlayed, DateTimeKind.Utc);
                    anyRecent |= utc >= from;
                    if (utc >= from && utc < to)
                    {
                        yield return (item, utc);
                    }
                }

                if (!anyRecent || items.Count < PageSize)
                {
                    yield break;
                }
            }

            _logger.LogInformation("Kinojahr: mehr als {Count} gesehene Titel durchsucht, ältere bleiben unberücksichtigt", MaxPages * PageSize);
        }

        // Folgen zählen für ihre Serie: Name, Genres und Darsteller kommen von der Serie
        private List<YearPlay> ToYearPlays(User user, List<(BaseItem Item, DateTime At, double Minutes, bool Watched)> plays, LocalClock clock)
        {
            var titles = new Dictionary<Guid, BaseItem>();
            foreach (var play in plays)
            {
                var titleId = play.Item is Episode episode && episode.SeriesId != Guid.Empty ? episode.SeriesId : play.Item.Id;
                if (!titles.ContainsKey(titleId))
                {
                    var title = titleId == play.Item.Id ? play.Item : _libraryManager.GetItemById(titleId);
                    titles[titleId] = title != null && title.IsVisibleStandalone(user) ? title : play.Item;
                }
            }

            var people = PeopleLookup.Load(_libraryManager, titles.Values.Select(t => t.Id));
            var actors = titles.ToDictionary(
                t => t.Key,
                t => (IReadOnlyList<string>)PeopleLookup.Get(_libraryManager, people, t.Value.Id)
                    .Where(p => p.Type == PersonKind.Actor && !string.IsNullOrWhiteSpace(p.Name))
                    .Select(p => p.Name)
                    .Take(MaxActorsPerTitle)
                    .ToList());

            return plays.Select(play =>
            {
                var isEpisode = play.Item is Episode;
                var titleId = isEpisode && ((Episode)play.Item).SeriesId != Guid.Empty ? ((Episode)play.Item).SeriesId : play.Item.Id;
                var title = titles[titleId];
                return new YearPlay
                {
                    ItemId = play.Item.Id,
                    TitleId = titleId,
                    TitleName = title is Episode orphan ? orphan.SeriesName ?? orphan.Name ?? string.Empty : title.Name ?? string.Empty,
                    IsSeries = isEpisode,
                    At = clock.ToLocal(play.At),
                    Minutes = play.Minutes,
                    Watched = play.Watched,
                    Genres = title.Genres ?? Array.Empty<string>(),
                    People = actors[titleId]
                };
            }).ToList();
        }
    }
}
