using System;
using System.Collections.Generic;
using System.Linq;
using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.LocalRecs.Configuration
{
    /// <summary>
    /// Plugin configuration.
    /// </summary>
    public class PluginConfiguration : BasePluginConfiguration
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PluginConfiguration"/> class.
        /// </summary>
        public PluginConfiguration()
        {
            MovieRecommendationCount = 25;
            TvRecommendationCount = 25;
            FavoriteBoost = 2.0;
            RecentWatchBoost = 1.0;
            RecencyDecayHalfLifeDays = 365.0;
            MinWatchedItemsForPersonalization = 3;
            MaxVocabularyActors = 500;
            MaxVocabularyDirectors = 0;
            MaxVocabularyTags = 500;
            EnableRatingProximity = true;
            RatingProximityWeight = 0.2;
            MinCommunityRating = 5.0;
            RatingQualityWeight = 0.15;
            IgnoredRecommendationDays = 14;
            IgnoredRecommendationPauseDays = 35;
            AbortedStartPauseDays = 28;
            EnableCollectionNextParts = true;
            ShowRecommendationReason = true;
            WorldDefinitions = Worlds.WorldDefinition.DefaultDefinitions;
            MinWorldItems = 5;
            WorldListSource = Worlds.WorldListSource.DefaultUrl;
            FanartApiKey = string.Empty;
            WebHomeEnabled = false;
            WebThemeEnabled = false;
            WebProfilesEnabled = false;
            AvatarsEnabled = true;
            AvatarCatalogUrl = Avatars.AvatarService.DefaultCatalogUrl;
            AvatarExtraCatalogUrls = string.Empty;
            EpgSeriesByEpisodeNumber = true;
            EpgSeriesBySubTitle = true;
            EpgMovieRule = true;
            EpgMovieMinMinutes = 75;
            EpgMovieByDirector = true;
            EpgMovieByYear = false;
            EpgMovieByImdb = true;
            EpgMovieCategories = "Spielfilm";
            EpgNoMovieCategories = "Dokumentation, Doku, Dokumentarfilm, Dokumentarreihe, Reportage, Magazin, Reisen";
            EpgOtherCategories = "Teleshopping, Shopping, Dauerwerbesendung, Verkaufssendung";
            EpgOtherChannels = "HSE, QVC, 1-2-3.tv, 123.tv, Juwelo, mediashop, Channel21, Pearl, Sonnenklar";
            EpgKidsCategories = "Kinder, Kindersendung, Kinderserie, Kinderfilm, Kids, Children, Zeichentrick";
            EpgKidsChannels = "KiKA, Super RTL, Toggo, Disney Channel, Nickelodeon, Nick Jr, Cartoon Network, Boomerang, Junior";
            EpgNewsCategories = "Nachrichten, News, Nachrichtenmagazin";
            EpgNewsChannels = "tagesschau24, n-tv, ntv, WELT, euronews";
            EpgSportsCategories = "Sport, Fußball, Fussball, Tennis, Handball, Basketball, Eishockey, Motorsport, Formel 1, Radsport, Leichtathletik, Wintersport, Darts, Golf, Boxen";
            EpgSportsChannels = "Sky Sport, Sport1, Eurosport, DAZN, sportdigital, MagentaSport";
            WebPlayerUserIds = System.Array.Empty<string>();
            WebPlayerForAll = true;
            WebDiagnostics = false;
            EnableExternalSimilarity = true;
            ExternalSimilarityWeight = 0.25;
            ExternalSimilarityCacheDays = 7;
            ExternalSimilarityMaxLookupsPerRun = 400;
            TmdbApiKey = string.Empty;
            UseJellyfinTmdbKey = true;
            TraktClientId = string.Empty;
            TraktClientSecret = string.Empty;
            EnableTraktPersonal = true;
            EnableDaypart = true;
            DaypartWeight = 0.15;
            EnableBehaviorSignals = true;
            InterestWeight = 0.35;
            EnableWatchRhythm = true;
            WatchRhythmWeight = 0.3;
            BehaviorRetentionDays = 365;
            BehaviorMaxEntries = 1000;
            InterestDecayDays = 30;
            TraktPersonalWeight = 0.5;
            CalendarPublicUrl = string.Empty;
            CalendarAlarmMinutes = 10;
            MovieSectionTitle = "Empfohlene Filme für dich";
            TvSectionTitle = "Empfohlene Serien für dich";
            EnableLiveTvTracking = true;
            LiveTvMinMinutes = 3;
            LiveTvTitleMatchMinutes = 15;
            LiveTvExcludedGenres = "Nachrichten, News, Wetter";
            LiveTvHistoryDays = 180;
            EnableLiveTvSection = true;
            LiveTvSectionTitle = "Heute im TV für dich";
            EnableMovieSeriesSection = true;
            MovieSeriesSectionTitle = "Filmreihen für dich";
            EnableSeasonal = true;
            SeasonalMinItems = 4;
            SeasonalValentine = false;
            MomentsNewThisWeek = true;
            NewThisWeekDays = 14;
            MomentsCinema = true;
            MomentsAnniversaries = true;
            MomentsYearAgo = true;
            MomentsOnTvToday = true;
            EnableUpcoming = true;
            EnableDiscoverRows = true;
            DiscoverKinoCheck = true;
            WorldsShowMissing = true;
            SonarrUrl = string.Empty;
            SonarrApiKey = string.Empty;
            RadarrUrl = string.Empty;
            RadarrApiKey = string.Empty;
            UpcomingSeriesDays = 14;
            UpcomingMovieDays = 30;
            LiveTvLookaheadHours = 24;
            LiveTvRecommendationCount = 20;
            LiveTvTimeZone = "Europe/Berlin";
            LiveTvRegularDays = 3;
            LiveTvXmltvSource = string.Empty;
        }

        /// <summary>
        /// Gets or sets on how many different days a show must have been watched live to count as a regular show.
        /// </summary>
        public int LiveTvRegularDays { get; set; }

        /// <summary>
        /// Gets or sets an additional XMLTV file (path or http(s) URL, .xml or .xml.gz) from which actors, directors,
        /// production year and country of live TV programs are read. Empty = off.
        /// </summary>
        public string LiveTvXmltvSource { get; set; }

        /// <summary>
        /// Gets or sets the time zone used to display broadcast times (e.g. "Europe/Berlin"; empty = server time zone).
        /// </summary>
        public string LiveTvTimeZone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether watched live TV programs are recorded and used for recommendations.
        /// </summary>
        public bool EnableLiveTvTracking { get; set; }

        /// <summary>
        /// Gets or sets the minimum minutes a program must be watched to count (shorter views are treated as zapping).
        /// </summary>
        public int LiveTvMinMinutes { get; set; }

        /// <summary>
        /// Gets or sets the total minutes of a title watched live after which a library item with the same title
        /// counts as watched for the library recommendations.
        /// </summary>
        public int LiveTvTitleMatchMinutes { get; set; }

        /// <summary>
        /// Gets or sets the comma separated genres that are ignored for live TV (e.g. news running in the background).
        /// </summary>
        public string LiveTvExcludedGenres { get; set; }

        /// <summary>
        /// Gets or sets the number of days live TV watch history is kept.
        /// </summary>
        public int LiveTvHistoryDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the home screen section with upcoming live TV programs is shown.
        /// </summary>
        public bool EnableLiveTvSection { get; set; }

        /// <summary>
        /// Gets or sets the title of the live TV section on the home screen.
        /// </summary>
        public string LiveTvSectionTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the home screen section „Filmreihen für dich“ is shown (since 12.45.0).
        /// </summary>
        public bool EnableMovieSeriesSection { get; set; }

        /// <summary>
        /// Gets or sets the title of the movie series section.
        /// </summary>
        public string MovieSeriesSectionTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether „Passend zur Jahreszeit“ is shown (Christmas, New Year's Eve, Halloween, Easter; since 12.45.0).
        /// </summary>
        public bool EnableSeasonal { get; set; }

        /// <summary>
        /// Gets or sets the minimum number of titles before the seasonal row appears.
        /// </summary>
        public int SeasonalMinItems { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Valentine's Day (7–14 February) counts as season.
        /// </summary>
        public bool SeasonalValentine { get; set; }

        /// <summary>Gets or sets a value indicating whether „Neu diese Woche“ is shown (since 12.46.0).</summary>
        public bool MomentsNewThisWeek { get; set; }

        /// <summary>Gets or sets the days „Neu diese Woche“ looks back (7–30).</summary>
        public int NewThisWeekDays { get; set; }

        /// <summary>Gets or sets a value indicating whether „Vor dem Kinostart“ is shown (since 12.46.0).</summary>
        public bool MomentsCinema { get; set; }

        /// <summary>Gets or sets a value indicating whether „Heute vor X Jahren“ is shown (since 12.46.0).</summary>
        public bool MomentsAnniversaries { get; set; }

        /// <summary>Gets or sets a value indicating whether „Vor einem Jahr hast du …“ is shown (since 12.46.0).</summary>
        public bool MomentsYearAgo { get; set; }

        /// <summary>Gets or sets a value indicating whether „Läuft heute im TV – auch hier“ is shown (since 12.46.0).</summary>
        public bool MomentsOnTvToday { get; set; }

        /// <summary>Gets or sets a value indicating whether „Demnächst“ (Sonarr/Radarr) is shown (since 12.48.0).</summary>
        public bool EnableUpcoming { get; set; }

        /// <summary>Gets or sets a value indicating whether the discover rows from TMDB are shown („Demnächst im Kino“, „Neu dieses Jahr“, since 12.54.0).</summary>
        public bool EnableDiscoverRows { get; set; }

        /// <summary>Gets or sets a value indicating whether German trailers are looked up at KinoCheck when TMDB has none (since 12.57.0).</summary>
        public bool DiscoverKinoCheck { get; set; }

        /// <summary>Gets or sets a value indicating whether worlds also list titles of the world list that are not in the library (to request via Jellyseerr, since 12.60.0).</summary>
        public bool WorldsShowMissing { get; set; }

        /// <summary>Gets or sets Sonarr's address, e.g. http://host:8989.</summary>
        public string SonarrUrl { get; set; }

        /// <summary>Gets or sets Sonarr's API key (never logged or backed up).</summary>
        public string SonarrApiKey { get; set; }

        /// <summary>Gets or sets Radarr's address, e.g. http://host:7878.</summary>
        public string RadarrUrl { get; set; }

        /// <summary>Gets or sets Radarr's API key (never logged or backed up).</summary>
        public string RadarrApiKey { get; set; }

        /// <summary>Gets or sets the days „Demnächst“ looks ahead for episodes (1–60).</summary>
        public int UpcomingSeriesDays { get; set; }

        /// <summary>Gets or sets the days „Demnächst“ looks ahead for movies (1–90).</summary>
        public int UpcomingMovieDays { get; set; }

        /// <summary>
        /// Gets or sets how many hours ahead the live TV section looks.
        /// </summary>
        public int LiveTvLookaheadHours { get; set; }

        /// <summary>
        /// Gets or sets the maximum number of programs in the live TV section.
        /// </summary>
        public int LiveTvRecommendationCount { get; set; }

        /// <summary>
        /// Gets or sets the title of the movie section on the home screen.
        /// </summary>
        public string MovieSectionTitle { get; set; }

        /// <summary>
        /// Gets or sets the title of the series section on the home screen.
        /// </summary>
        public string TvSectionTitle { get; set; }

        /// <summary>
        /// Gets or sets the number of movie recommendations to generate per user.
        /// </summary>
        public int MovieRecommendationCount { get; set; }

        /// <summary>
        /// Gets or sets the number of TV recommendations to generate per user.
        /// </summary>
        public int TvRecommendationCount { get; set; }

        /// <summary>
        /// Gets or sets the boost multiplier for favorite items.
        /// </summary>
        public double FavoriteBoost { get; set; }

        /// <summary>
        /// Gets or sets the amplification factor for recently watched items.
        /// A just-watched item (decay=1) receives weight × (1 + RecentWatchBoost).
        /// Set to 0 to disable; default is 1.0.
        /// </summary>
        public double RecentWatchBoost { get; set; }

        /// <summary>
        /// Gets or sets the recency decay half-life in days.
        /// </summary>
        public double RecencyDecayHalfLifeDays { get; set; }

        /// <summary>
        /// Gets or sets the minimum watched items required for personalization.
        /// </summary>
        public int MinWatchedItemsForPersonalization { get; set; }

        /// <summary>
        /// Gets or sets the maximum vocabulary size for actors (0 = unlimited).
        /// </summary>
        public int MaxVocabularyActors { get; set; }

        /// <summary>
        /// Gets or sets the maximum vocabulary size for directors (0 = unlimited).
        /// </summary>
        public int MaxVocabularyDirectors { get; set; }

        /// <summary>
        /// Gets or sets the maximum vocabulary size for tags (0 = unlimited).
        /// </summary>
        public int MaxVocabularyTags { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to enable rating proximity weighting.
        /// When enabled, items with ratings closer to the user's average ratings get a boost.
        /// </summary>
        public bool EnableRatingProximity { get; set; }

        /// <summary>
        /// Gets or sets the weight for rating proximity in final score (0.0 to 1.0).
        /// 0.0 = pure content similarity, 1.0 = pure rating match.
        /// Default: 0.2 (20% rating proximity, 80% content similarity).
        /// </summary>
        public double RatingProximityWeight { get; set; }

        /// <summary>
        /// Gets or sets the minimum community rating (0-10) of recommended movies and series.
        /// Titles without a rating are always allowed. 0 = off. Default: 5.0.
        /// </summary>
        public double MinCommunityRating { get; set; }

        /// <summary>
        /// Gets or sets how much the community rating itself raises the score (0.0 to 1.0).
        /// Well rated titles rank higher among similarly matching ones. Default: 0.15.
        /// </summary>
        public double RatingQualityWeight { get; set; }

        /// <summary>
        /// Gets or sets after how many days a recommended but never watched title slowly moves back
        /// (2 % per day, down to half the score). 0 = off. Default: 14.
        /// </summary>
        public int IgnoredRecommendationDays { get; set; }

        /// <summary>
        /// Gets or sets for how many days a title is held back after it stood <see cref="IgnoredRecommendationDays"/> days
        /// in the row without being watched (rotation). 0 = off. Default: 35.
        /// </summary>
        public int IgnoredRecommendationPauseDays { get; set; }

        /// <summary>
        /// Gets or sets for how many days a movie is not recommended after it was started but stopped right away
        /// (play count without progress – Jellyfin keeps no position below 5 %). 0 = off. Default: 28.
        /// </summary>
        public int AbortedStartPauseDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the next unwatched part of a started film series (Jellyfin collection)
        /// is put at the front of the movie row. Default: true.
        /// </summary>
        public bool EnableCollectionNextParts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the reason ("Weil du … geschaut hast") is shown on the home screen cards. Default: true.
        /// </summary>
        public bool ShowRecommendationReason { get; set; }

        /// <summary>
        /// Gets or sets the worlds (one per line: Name | Studios | Collections, comma separated partial names).
        /// </summary>
        public string WorldDefinitions { get; set; }

        /// <summary>
        /// Gets or sets the minimum number of titles a world needs to be offered. Default: 5.
        /// </summary>
        public int MinWorldItems { get; set; }

        /// <summary>
        /// Gets or sets the maintained world list (URL or path of a <c>welten.json</c>). Default: the list in the plugin
        /// repository on GitHub. Empty = only the rules from <see cref="WorldDefinitions"/>.
        /// </summary>
        public string WorldListSource { get; set; }

        /// <summary>
        /// Gets or sets the personal fanart.tv API key. Used for world logos of the form "fanart:collection/{id}".
        /// Empty = only other logo sources (e.g. TMDB company logos).
        /// </summary>
        public string FanartApiKey { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Jellyfin Web (browser and the iOS/Android apps) shows the start page
        /// in Quallenkino style with all rows of the TV app (needs the plugin "File Transformation").
        /// </summary>
        public bool WebHomeEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Jellyfin Web uses the Quallenkino colors (dark blue, violet-blue gradient).
        /// </summary>
        public bool WebThemeEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Jellyfin Web shows the "Wer schaut?" profile picker (logins stay in the browser, no PIN).
        /// </summary>
        public bool WebProfilesEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether users can choose a profile image from figure icons and a color.
        /// </summary>
        public bool AvatarsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the catalog of the profile images (icons.json, URL or local path; empty = default in Quallenkino-Welten).
        /// </summary>
        public string AvatarCatalogUrl { get; set; }

        /// <summary>
        /// Gets or sets additional catalogs of profile images (one URL or path per line); their categories are added.
        /// </summary>
        public string AvatarExtraCatalogUrls { get; set; }

        /// <summary>Gets or sets a value indicating whether an episode number (xmltv_ns or onscreen) makes a series episode (EPG rule).</summary>
        public bool EpgSeriesByEpisodeNumber { get; set; }

        /// <summary>Gets or sets a value indicating whether a sub-title makes a series episode if it is no movie (EPG rule).</summary>
        public bool EpgSeriesBySubTitle { get; set; }

        /// <summary>Gets or sets a value indicating whether the movie rule is on (EPG rule).</summary>
        public bool EpgMovieRule { get; set; }

        /// <summary>Gets or sets the minimum length of a movie in minutes.</summary>
        public int EpgMovieMinMinutes { get; set; }

        /// <summary>Gets or sets a value indicating whether a director counts as movie evidence.</summary>
        public bool EpgMovieByDirector { get; set; }

        /// <summary>Gets or sets a value indicating whether a production year alone counts as movie evidence (off by default; replaces EpgMovieByDate of 12.26.0).</summary>
        public bool EpgMovieByYear { get; set; }

        /// <summary>Gets or sets a value indicating whether an IMDb link counts as movie evidence.</summary>
        public bool EpgMovieByImdb { get; set; }

        /// <summary>Gets or sets categories that count as movie evidence (only with the minimum length).</summary>
        public string EpgMovieCategories { get; set; }

        /// <summary>Gets or sets categories that never make a movie (documentaries).</summary>
        public string EpgNoMovieCategories { get; set; }

        /// <summary>Gets or sets categories that are never movie or series (teleshopping).</summary>
        public string EpgOtherCategories { get; set; }

        /// <summary>Gets or sets channels whose programmes are never movie or series (shopping channels).</summary>
        public string EpgOtherChannels { get; set; }

        /// <summary>Gets or sets the kids categories.</summary>
        public string EpgKidsCategories { get; set; }

        /// <summary>Gets or sets the kids channels (name contains).</summary>
        public string EpgKidsChannels { get; set; }

        /// <summary>Gets or sets the news categories.</summary>
        public string EpgNewsCategories { get; set; }

        /// <summary>Gets or sets the news channels.</summary>
        public string EpgNewsChannels { get; set; }

        /// <summary>Gets or sets the sports categories.</summary>
        public string EpgSportsCategories { get; set; }

        /// <summary>Gets or sets the sports channels.</summary>
        public string EpgSportsChannels { get; set; }

        /// <summary>
        /// Gets or sets the users (IDs without dashes) who get the Quallenkino-style player in Jellyfin Web (test, opt-in).
        /// </summary>
        public string[] WebPlayerUserIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether every user gets the Quallenkino player (default since 12.29.0; otherwise only the listed users).
        /// </summary>
        public bool WebPlayerForAll { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Jellyfin Web reports errors and the last steps before a crash to the server log (since 12.30.0).
        /// </summary>
        public bool WebDiagnostics { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether public similarity lists (TMDB, optionally Trakt) are used as an extra signal (since 12.33.0).
        /// Only title IDs of the library are sent, never users or watch history.
        /// </summary>
        public bool EnableExternalSimilarity { get; set; }

        /// <summary>
        /// Gets or sets the weight of the public similarity lists (0 = off, 1 = as strong as the own similarity).
        /// </summary>
        public double ExternalSimilarityWeight { get; set; }

        /// <summary>
        /// Gets or sets how many days a fetched list is kept before it is fetched again.
        /// </summary>
        public int ExternalSimilarityCacheDays { get; set; }

        /// <summary>
        /// Gets or sets how many titles are looked up at most per run (the rest follows in the next runs).
        /// </summary>
        public int ExternalSimilarityMaxLookupsPerRun { get; set; }

        /// <summary>
        /// Gets or sets an own TMDB API key (v3 key or v4 read token). Empty = the key of Jellyfin's TMDb plugin.
        /// </summary>
        public string TmdbApiKey { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the key of Jellyfin's TMDb plugin (its setting or its built-in key) is used when no own key is set.
        /// </summary>
        public bool UseJellyfinTmdbKey { get; set; }

        /// <summary>
        /// Gets or sets the client ID of an own Trakt API app for public "related" lists. Empty = Trakt is not used.
        /// </summary>
        public string TraktClientId { get; set; }

        /// <summary>
        /// Gets or sets the client secret of the own Trakt API app (needed for the login of users with a code).
        /// </summary>
        public string TraktClientSecret { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether personal Trakt recommendations are used for users with a Trakt account
        /// (own login in Quallenkino, or the link of the Trakt plugin read only). Each user can switch it off (since 12.33.0).
        /// </summary>
        public bool EnableTraktPersonal { get; set; }

        /// <summary>
        /// Gets or sets the weight of the personal Trakt recommendations (0 = off).
        /// </summary>
        public double TraktPersonalWeight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the time of day counts: order of the recommendation rows and genres typical
        /// for the time of day (since 12.36.0).
        /// </summary>
        public bool EnableDaypart { get; set; }

        /// <summary>
        /// Gets or sets how strongly genres typical for the time of day move titles up (0 = off).
        /// </summary>
        public double DaypartWeight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether searches and viewed titles (detail page opened) are noted as short-term
        /// interest (since 12.36.0). Each user can switch it off; entries are kept <see cref="BehaviorRetentionDays"/> days.
        /// </summary>
        public bool EnableBehaviorSignals { get; set; }

        /// <summary>
        /// Gets or sets how strongly recent searches and viewed titles move similar titles up (0 = off).
        /// </summary>
        public double InterestWeight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the learned watch rhythm counts: weekday evenings and close to the usual
        /// bedtime shorter titles move up (since 12.46.0).
        /// </summary>
        public bool EnableWatchRhythm { get; set; }

        /// <summary>
        /// Gets or sets how strongly the watch rhythm moves titles (0 = off).
        /// </summary>
        public double WatchRhythmWeight { get; set; }

        /// <summary>
        /// Gets or sets how many days searches and viewed titles are kept (7–1095, since 12.37.0).
        /// </summary>
        public int BehaviorRetentionDays { get; set; }

        /// <summary>
        /// Gets or sets how many searches and how many viewed titles are kept per user (50–5000, since 12.37.0).
        /// </summary>
        public int BehaviorMaxEntries { get; set; }

        /// <summary>
        /// Gets or sets after how many days a search or viewed title counts only a third (3–365, since 12.37.0).
        /// </summary>
        public int InterestDecayDays { get; set; }

        /// <summary>
        /// Gets or sets the revision of the stored settings; older settings are updated once when the plugin loads.
        /// </summary>
        public int ConfigRevision { get; set; }

        /// <summary>
        /// Gets or sets the public address of the server for calendar links (e.g. https://jellyfin.example.org).
        /// Empty = taken from the request.
        /// </summary>
        public string CalendarPublicUrl { get; set; }

        /// <summary>
        /// Gets or sets the reminder before a remembered programme in minutes (0 = no alarm).
        /// </summary>
        public int CalendarAlarmMinutes { get; set; }

        /// <summary>
        /// Updates settings stored by older versions (once): 1 = „Reisen“ added to „Nie Film“.
        /// </summary>
        /// <returns>True if something changed.</returns>
        public bool Migrate()
        {
            if (ConfigRevision >= 1)
            {
                return false;
            }

            var categories = (EpgNoMovieCategories ?? string.Empty).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
            if (!categories.Contains("Reisen", StringComparer.OrdinalIgnoreCase))
            {
                categories.Add("Reisen");
                EpgNoMovieCategories = string.Join(", ", categories);
            }

            ConfigRevision = 1;
            return true;
        }

        /// <summary>
        /// Checks the configuration with <see cref="Validate"/> and limits invalid values to safe ones, so that a wrong
        /// number in the settings file (e.g. a half-life of 0) cannot make every computation fail. Called when the
        /// settings are loaded and before they are saved.
        /// </summary>
        /// <returns>What was wrong before the correction, empty if nothing.</returns>
        public List<string> Normalize()
        {
            var errors = Validate();
            if (errors.Count == 0)
            {
                return errors;
            }

            var defaults = new PluginConfiguration();
            MovieRecommendationCount = Math.Max(0, MovieRecommendationCount);
            TvRecommendationCount = Math.Max(0, TvRecommendationCount);
            MinWatchedItemsForPersonalization = Math.Max(0, MinWatchedItemsForPersonalization);
            MaxVocabularyActors = Math.Max(0, MaxVocabularyActors);
            MaxVocabularyDirectors = Math.Max(0, MaxVocabularyDirectors);
            MaxVocabularyTags = Math.Max(0, MaxVocabularyTags);
            FavoriteBoost = Limit(FavoriteBoost, 0, double.MaxValue, defaults.FavoriteBoost);
            RecentWatchBoost = Limit(RecentWatchBoost, 0, double.MaxValue, defaults.RecentWatchBoost);
            RecencyDecayHalfLifeDays = RecencyDecayHalfLifeDays > 0 ? RecencyDecayHalfLifeDays : defaults.RecencyDecayHalfLifeDays;
            RatingProximityWeight = Limit(RatingProximityWeight, 0, 1, defaults.RatingProximityWeight);
            MinCommunityRating = Limit(MinCommunityRating, 0, 10, defaults.MinCommunityRating);
            RatingQualityWeight = Limit(RatingQualityWeight, 0, 1, defaults.RatingQualityWeight);
            return errors;
        }

        /// <summary>
        /// Validates the configuration and returns validation errors.
        /// </summary>
        /// <returns>List of validation error messages, empty if valid.</returns>
        public List<string> Validate()
        {
            var errors = new List<string>();

            if (MovieRecommendationCount < 0)
            {
                errors.Add("MovieRecommendationCount must be non-negative");
            }

            if (TvRecommendationCount < 0)
            {
                errors.Add("TvRecommendationCount must be non-negative");
            }

            if (!(FavoriteBoost >= 0))
            {
                errors.Add("FavoriteBoost must be non-negative");
            }

            if (!(RecentWatchBoost >= 0))
            {
                errors.Add("RecentWatchBoost must be non-negative");
            }

            if (!(RecencyDecayHalfLifeDays > 0))
            {
                errors.Add("RecencyDecayHalfLifeDays must be positive");
            }

            if (MinWatchedItemsForPersonalization < 0)
            {
                errors.Add("MinWatchedItemsForPersonalization must be non-negative");
            }

            if (MaxVocabularyActors < 0)
            {
                errors.Add("MaxVocabularyActors must be non-negative (0 = unlimited)");
            }

            if (MaxVocabularyDirectors < 0)
            {
                errors.Add("MaxVocabularyDirectors must be non-negative (0 = unlimited)");
            }

            if (MaxVocabularyTags < 0)
            {
                errors.Add("MaxVocabularyTags must be non-negative (0 = unlimited)");
            }

            if (!(RatingProximityWeight >= 0 && RatingProximityWeight <= 1))
            {
                errors.Add("RatingProximityWeight must be between 0.0 and 1.0");
            }

            if (!(MinCommunityRating >= 0 && MinCommunityRating <= 10))
            {
                errors.Add("MinCommunityRating must be between 0 and 10");
            }

            if (!(RatingQualityWeight >= 0 && RatingQualityWeight <= 1))
            {
                errors.Add("RatingQualityWeight must be between 0.0 and 1.0");
            }

            return errors;
        }

        // Keine Zahl (NaN) → Standardwert, sonst auf den Bereich begrenzt
        private static double Limit(double value, double min, double max, double fallback)
            => double.IsNaN(value) ? fallback : Math.Clamp(value, min, max);
    }
}
