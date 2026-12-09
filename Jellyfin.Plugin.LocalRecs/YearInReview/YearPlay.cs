using System;
using System.Collections.Generic;

namespace Jellyfin.Plugin.LocalRecs.YearInReview
{
    /// <summary>
    /// Eine Wiedergabe für den Jahresrückblick: entweder aus dem Abspiel-Journal (echte Minuten) oder als Näherung aus
    /// Jellyfins „zuletzt gesehen“ (einmal, mit der Laufzeit des Titels).
    /// </summary>
    public sealed class YearPlay
    {
        /// <summary>Gets or sets the movie or episode.</summary>
        public Guid ItemId { get; set; }

        /// <summary>Gets or sets the title the play counts for: the movie, or the series of an episode.</summary>
        public Guid TitleId { get; set; }

        /// <summary>Gets or sets the name of the movie or series.</summary>
        public string TitleName { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether the item is an episode (the title is a series).</summary>
        public bool IsSeries { get; set; }

        /// <summary>Gets or sets when it was played, in the user's local time.</summary>
        public DateTime At { get; set; }

        /// <summary>Gets or sets the minutes watched.</summary>
        public double Minutes { get; set; }

        /// <summary>Gets or sets a value indicating whether the item counts as watched (finished). Stopped plays only add time.</summary>
        public bool Watched { get; set; }

        /// <summary>Gets or sets the genres of the movie or series.</summary>
        public IReadOnlyList<string> Genres { get; set; } = Array.Empty<string>();

        /// <summary>Gets or sets the main actors of the movie or series.</summary>
        public IReadOnlyList<string> People { get; set; } = Array.Empty<string>();
    }
}
