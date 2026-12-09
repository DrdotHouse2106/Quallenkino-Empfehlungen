using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Jellyfin.Plugin.LocalRecs.YearInReview
{
    /// <summary>
    /// Rechnet den Jahresrückblick aus einer Liste von Wiedergaben. Reine Funktionen ohne Jellyfin – woher die Wiedergaben
    /// kommen (Journal oder Näherung), entscheidet <see cref="YearInReviewService"/>.
    /// </summary>
    public static class YearInReviewCalculator
    {
        /// <summary>Fewer watched movies and episodes than this in a year: no review.</summary>
        public const int MinTitles = 5;

        /// <summary>Number of genres in the answer.</summary>
        public const int MaxGenres = 5;

        /// <summary>Number of movies and series in the answer.</summary>
        public const int MaxItems = 10;

        /// <summary>Number of actors in the answer.</summary>
        public const int MaxPeople = 5;

        /// <summary>An actor is named from this many movies and series.</summary>
        public const int MinPersonTitles = 2;

        /// <summary>
        /// Computes the review of a year.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="plays">The plays (others than those of the year are ignored).</param>
        /// <returns>The review; <see cref="YearInReviewResult.Available"/> is false with too little data.</returns>
        public static YearInReviewResult Compute(int year, IEnumerable<YearPlay> plays)
        {
            ArgumentNullException.ThrowIfNull(plays);
            var all = plays.Where(p => p.At.Year == year).OrderBy(p => p.At).ToList();
            var watched = all.Where(p => p.Watched).ToList();
            var movies = watched.Where(p => !p.IsSeries).Select(p => p.ItemId).Distinct().Count();
            var episodes = watched.Where(p => p.IsSeries).Select(p => p.ItemId).Distinct().Count();
            var result = new YearInReviewResult { Year = year };
            if (movies + episodes < MinTitles)
            {
                return result;
            }

            // Je Titel (Film bzw. Serie) zählen Genres und Darsteller einmal
            var titles = watched.GroupBy(p => p.TitleId).Select(g => g.First()).ToList();
            var watchedTitles = titles.Select(t => t.TitleId).ToHashSet();
            var first = watched[0];

            result.Available = true;
            result.Hours = Math.Round(all.Sum(p => Math.Max(0, p.Minutes)) / 60.0, 1);
            result.Movies = movies;
            result.Episodes = episodes;
            result.Series = watched.Where(p => p.IsSeries).Select(p => p.TitleId).Distinct().Count();
            result.TopGenres = Top(titles.Select(t => t.Genres), 1, MaxGenres);
            var people = Top(titles.Select(t => t.People), MinPersonTitles, MaxPeople);
            result.TopPeople = people.Count > 0 ? people : null;
            result.TopItems = all
                .Where(p => watchedTitles.Contains(p.TitleId))
                .GroupBy(p => p.TitleId)
                .Select(g => new YearInReviewResult.TopItem
                {
                    Id = g.Key.ToString("N"),
                    Name = g.First().TitleName,
                    Type = TypeName(g.First()),
                    Count = g.Count(p => p.Watched),
                    Minutes = (int)Math.Round(g.Sum(p => Math.Max(0, p.Minutes)))
                })
                .OrderByDescending(i => i.Minutes)
                .ThenByDescending(i => i.Count)
                .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                .Take(MaxItems)
                .ToList();
            result.BusiestMonth = all
                .GroupBy(p => p.At.Month)
                .OrderByDescending(g => g.Sum(p => Math.Max(0, p.Minutes)))
                .ThenByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .First().Key;
            result.LongestStreakDays = LongestStreak(all.Select(p => DateOnly.FromDateTime(p.At)));
            result.FirstItem = new YearInReviewResult.FirstTitle
            {
                Id = first.TitleId.ToString("N"),
                Name = first.TitleName,
                Type = TypeName(first),
                Date = first.At.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            };
            return result;
        }

        /// <summary>
        /// Gets the longest run of days in a row.
        /// </summary>
        /// <param name="days">The days (in any order, also repeated).</param>
        /// <returns>The length of the longest run, 0 without days.</returns>
        public static int LongestStreak(IEnumerable<DateOnly> days)
        {
            ArgumentNullException.ThrowIfNull(days);
            var longest = 0;
            var current = 0;
            DateOnly? previous = null;
            foreach (var day in days.Distinct().OrderBy(d => d))
            {
                current = previous != null && previous.Value.AddDays(1) == day ? current + 1 : 1;
                longest = Math.Max(longest, current);
                previous = day;
            }

            return longest;
        }

        private static string TypeName(YearPlay play) => play.IsSeries ? "Series" : "Movie";

        // Häufigste Namen: jeder Titel zählt einen Namen höchstens einmal, Groß-/Kleinschreibung egal
        private static List<YearInReviewResult.NamedCount> Top(IEnumerable<IReadOnlyList<string>> namesPerTitle, int minCount, int limit)
        {
            return namesPerTitle
                .SelectMany(names => names.Where(n => !string.IsNullOrWhiteSpace(n)).Select(n => n.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
                .GroupBy(n => n, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() >= minCount)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .Take(limit)
                .Select(g => new YearInReviewResult.NamedCount { Name = g.First(), Count = g.Count() })
                .ToList();
        }
    }
}
