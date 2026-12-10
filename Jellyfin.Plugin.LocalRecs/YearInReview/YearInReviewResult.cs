using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jellyfin.Plugin.LocalRecs.YearInReview
{
    /// <summary>
    /// Antwort von <c>GET /LocalRecs/YearInReview</c> („Dein Kinojahr“). Die Feldnamen sind mit den Apps vereinbart und
    /// deshalb fest klein geschrieben; Felder ohne Wert fehlen in der Antwort.
    /// </summary>
    public sealed class YearInReviewResult
    {
        /// <summary>Only Jellyfin's date of the last play.</summary>
        public const string BasisLastPlayed = "lastPlayed";

        /// <summary>Play journal for a part of the year, the date of the last play before.</summary>
        public const string BasisMixed = "mixed";

        /// <summary>The play journal covers the whole year.</summary>
        public const string BasisJournal = "journal";

        /// <summary>Gets or sets the year.</summary>
        [JsonPropertyName("year")]
        public int Year { get; set; }

        /// <summary>Gets or sets a value indicating whether there is enough data for the year.</summary>
        [JsonPropertyName("available")]
        public bool Available { get; set; }

        /// <summary>Gets or sets where the numbers come from: <c>lastPlayed</c>, <c>mixed</c> or <c>journal</c>.</summary>
        [JsonPropertyName("basis")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Basis { get; set; }

        /// <summary>Gets or sets the day (yyyy-MM-dd) since which plays are written to the journal.</summary>
        [JsonPropertyName("journalSince")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? JournalSince { get; set; }

        /// <summary>Gets or sets the number of titles not counted because they were marked as watched by hand.</summary>
        [JsonPropertyName("markedByHand")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? MarkedByHand { get; set; }

        /// <summary>Gets or sets the hours watched (one decimal).</summary>
        [JsonPropertyName("hours")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Hours { get; set; }

        /// <summary>Gets or sets the number of different movies watched.</summary>
        [JsonPropertyName("movies")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Movies { get; set; }

        /// <summary>Gets or sets the number of different episodes watched.</summary>
        [JsonPropertyName("episodes")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Episodes { get; set; }

        /// <summary>Gets or sets the number of different series with at least one watched episode.</summary>
        [JsonPropertyName("series")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Series { get; set; }

        /// <summary>Gets or sets the most watched genres (count = movies and series).</summary>
        [JsonPropertyName("topGenres")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyList<NamedCount>? TopGenres { get; set; }

        /// <summary>Gets or sets the movies and series with the most minutes.</summary>
        [JsonPropertyName("topItems")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyList<TopItem>? TopItems { get; set; }

        /// <summary>Gets or sets the actors seen in the most movies and series.</summary>
        [JsonPropertyName("topPeople")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyList<NamedCount>? TopPeople { get; set; }

        /// <summary>Gets or sets the month (1–12) with the most minutes.</summary>
        [JsonPropertyName("busiestMonth")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? BusiestMonth { get; set; }

        /// <summary>Gets or sets the longest run of days in a row with at least one play.</summary>
        [JsonPropertyName("longestStreakDays")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? LongestStreakDays { get; set; }

        /// <summary>Gets or sets the first title watched in the year.</summary>
        [JsonPropertyName("firstItem")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public FirstTitle? FirstItem { get; set; }

        /// <summary>A name with a count.</summary>
        public sealed class NamedCount
        {
            /// <summary>Gets or sets the name.</summary>
            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            /// <summary>Gets or sets the number of movies and series.</summary>
            [JsonPropertyName("count")]
            public int Count { get; set; }
        }

        /// <summary>A movie or series with the time watched.</summary>
        public sealed class TopItem
        {
            /// <summary>Gets or sets the Jellyfin item ID of the movie or series (without dashes).</summary>
            [JsonPropertyName("id")]
            public string Id { get; set; } = string.Empty;

            /// <summary>Gets or sets the name.</summary>
            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            /// <summary>Gets or sets the type: <c>Movie</c> or <c>Series</c>.</summary>
            [JsonPropertyName("type")]
            public string Type { get; set; } = string.Empty;

            /// <summary>Gets or sets the number of plays (movies) or watched episodes (series).</summary>
            [JsonPropertyName("count")]
            public int Count { get; set; }

            /// <summary>Gets or sets the minutes watched.</summary>
            [JsonPropertyName("minutes")]
            public int Minutes { get; set; }
        }

        /// <summary>The first title of the year.</summary>
        public sealed class FirstTitle
        {
            /// <summary>Gets or sets the Jellyfin item ID of the movie or series (without dashes).</summary>
            [JsonPropertyName("id")]
            public string Id { get; set; } = string.Empty;

            /// <summary>Gets or sets the name.</summary>
            [JsonPropertyName("name")]
            public string Name { get; set; } = string.Empty;

            /// <summary>Gets or sets the type: <c>Movie</c> or <c>Series</c>.</summary>
            [JsonPropertyName("type")]
            public string Type { get; set; } = string.Empty;

            /// <summary>Gets or sets the local day (yyyy-MM-dd).</summary>
            [JsonPropertyName("date")]
            public string Date { get; set; } = string.Empty;
        }
    }
}
