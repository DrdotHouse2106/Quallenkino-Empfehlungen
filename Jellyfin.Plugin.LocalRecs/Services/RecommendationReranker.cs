using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Plugin.LocalRecs.Models;

namespace Jellyfin.Plugin.LocalRecs.Services
{
    /// <summary>
    /// Feinschliff der Film- und Serienempfehlungen nach der Bewertung:
    /// <list type="bullet">
    /// <item>Titel, die schon lange in der Zeile stehen und nie geschaut wurden, rutschen nach und nach nach hinten.</item>
    /// <item>Höchstens ein Drittel der Zeile aus demselben Genre (Hauptgenre zählt voll, weitere Genres halb), der Rest wird aufgefüllt.</item>
    /// </list>
    /// </summary>
    public static class RecommendationReranker
    {
        /// <summary>
        /// How much a genre counts towards the genre limit when it is not the title's first genre.
        /// </summary>
        public const double SecondaryGenreWeight = 0.5;

        /// <summary>Score factor per day after the grace period.</summary>
        public const float PenaltyPerDay = 0.02f;

        /// <summary>Lowest score factor for long ignored titles.</summary>
        public const float MinFactor = 0.5f;

        /// <summary>
        /// Score factor for a title that has been recommended for <paramref name="shownDays"/> days without being watched.
        /// </summary>
        /// <param name="shownDays">Days the title has been in the row.</param>
        /// <param name="graceDays">Days without penalty (0 = off).</param>
        /// <returns>Factor between <see cref="MinFactor"/> and 1.</returns>
        public static float IgnoredFactor(double shownDays, int graceDays)
        {
            if (graceDays <= 0 || shownDays <= graceDays)
            {
                return 1f;
            }

            return Math.Max(MinFactor, 1f - (PenaltyPerDay * (float)(shownDays - graceDays)));
        }

        /// <summary>
        /// Puts the next parts of started film series at the front of the row (at most a quarter of the row).
        /// </summary>
        /// <param name="recommendations">The row so far (best first).</param>
        /// <param name="nextParts">Next parts with reason, most relevant first.</param>
        /// <param name="isAllowed">Filter for the next parts (e.g. minimum rating).</param>
        /// <param name="limit">Length of the row.</param>
        /// <returns>The new row.</returns>
        public static List<ScoredRecommendation> AddNextParts(
            IReadOnlyList<ScoredRecommendation> recommendations,
            IEnumerable<(Guid ItemId, string Reason)> nextParts,
            Func<Guid, bool> isAllowed,
            int limit)
        {
            ArgumentNullException.ThrowIfNull(recommendations);
            ArgumentNullException.ThrowIfNull(nextParts);
            ArgumentNullException.ThrowIfNull(isAllowed);
            if (limit <= 0)
            {
                return new List<ScoredRecommendation>();
            }

            var maxParts = Math.Max(1, (int)Math.Ceiling(limit / 4.0));
            var parts = nextParts.Where(p => isAllowed(p.ItemId)).GroupBy(p => p.ItemId).Select(g => g.First()).Take(maxParts).ToList();
            if (parts.Count == 0)
            {
                return recommendations.Take(limit).ToList();
            }

            var top = recommendations.Count > 0 ? recommendations.Max(r => r.Score) : 1f;
            var front = parts.Select((p, i) => new ScoredRecommendation(p.ItemId, top + (0.01f * (parts.Count - i))) { Reason = p.Reason });
            var ids = parts.Select(p => p.ItemId).ToHashSet();
            return front.Concat(recommendations.Where(r => !ids.Contains(r.ItemId))).Take(limit).ToList();
        }

        /// <summary>
        /// How many titles are stored behind a row of <paramref name="limit"/> titles. They move up when titles of the
        /// row are watched or started before the next run.
        /// </summary>
        /// <param name="limit">Length of the row.</param>
        /// <returns>Size of the reserve.</returns>
        public static int ReserveCount(int limit) => limit <= 0 ? 0 : Math.Max(3, (int)Math.Ceiling(limit / 4.0));

        /// <summary>
        /// Appends the reserve to a finished row: the best candidates that are not in the row and not held back.
        /// </summary>
        /// <param name="row">The finished row (see <see cref="Rerank"/>).</param>
        /// <param name="candidates">All scored candidates.</param>
        /// <param name="limit">Length of the row.</param>
        /// <param name="paused">Items held back for now.</param>
        /// <returns>The row followed by the reserve.</returns>
        public static List<ScoredRecommendation> WithReserve(
            IReadOnlyList<ScoredRecommendation> row,
            IEnumerable<ScoredRecommendation> candidates,
            int limit,
            IReadOnlySet<Guid>? paused = null)
        {
            ArgumentNullException.ThrowIfNull(row);
            ArgumentNullException.ThrowIfNull(candidates);
            var inRow = row.Select(r => r.ItemId).ToHashSet();
            return row
                .Concat(candidates
                    .Where(c => !inRow.Contains(c.ItemId) && (paused == null || !paused.Contains(c.ItemId)))
                    .OrderByDescending(c => c.Score)
                    .Take(ReserveCount(limit)))
                .ToList();
        }

        /// <summary>
        /// Applies the penalty for ignored titles and the genre limit, and returns the final row.
        /// </summary>
        /// <param name="scored">Scored candidates (more than <paramref name="limit"/>, best first).</param>
        /// <param name="metadata">Item metadata (for the genres).</param>
        /// <param name="shownSince">Since when each item has been recommended without being watched (UTC), by item ID.</param>
        /// <param name="now">Current time (UTC).</param>
        /// <param name="graceDays">Days without penalty (0 = off).</param>
        /// <param name="limit">Length of the row.</param>
        /// <param name="paused">Items held back for now (see <see cref="FeedbackStore.GetPaused"/>).</param>
        /// <returns>The final recommendations.</returns>
        public static List<ScoredRecommendation> Rerank(
            IEnumerable<ScoredRecommendation> scored,
            IReadOnlyDictionary<Guid, MediaItemMetadata> metadata,
            IReadOnlyDictionary<Guid, DateTime>? shownSince,
            DateTime now,
            int graceDays,
            int limit,
            IReadOnlySet<Guid>? paused = null)
        {
            ArgumentNullException.ThrowIfNull(scored);
            ArgumentNullException.ThrowIfNull(metadata);
            if (limit <= 0)
            {
                return new List<ScoredRecommendation>();
            }

            // Lange ignorierte Titel machen eine Weile Platz (Rotation)
            var adjusted = scored
                .Where(r => paused == null || !paused.Contains(r.ItemId))
                .Select(r =>
                {
                    if (shownSince == null || !shownSince.TryGetValue(r.ItemId, out var since))
                    {
                        return r;
                    }

                    var factor = IgnoredFactor((now - since).TotalDays, graceDays);
                    return factor >= 1f ? r : new ScoredRecommendation(r.ItemId, r.Score * factor) { Reason = r.Reason };
                })
                .OrderByDescending(r => r.Score)
                .ToList();

            var cap = Math.Max(2, (int)Math.Ceiling(limit / 3.0));
            // Das Hauptgenre zählt voll, jedes weitere Genre halb: so füllt sich die Zeile auch nicht mit Titeln,
            // die dasselbe Genre nur an zweiter Stelle tragen
            var perGenre = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var picked = new List<ScoredRecommendation>();
            var leftovers = new List<ScoredRecommendation>();
            foreach (var recommendation in adjusted)
            {
                if (picked.Count >= limit)
                {
                    break;
                }

                var genres = metadata.TryGetValue(recommendation.ItemId, out var item)
                    ? item.Genres.Distinct(StringComparer.OrdinalIgnoreCase).Select((genre, index) => (Genre: genre, Weight: index == 0 ? 1.0 : SecondaryGenreWeight)).ToList()
                    : new List<(string Genre, double Weight)>();
                if (genres.All(g => perGenre.GetValueOrDefault(g.Genre) + g.Weight <= cap))
                {
                    foreach (var (genre, weight) in genres)
                    {
                        perGenre[genre] = perGenre.GetValueOrDefault(genre) + weight;
                    }

                    picked.Add(recommendation);
                }
                else
                {
                    leftovers.Add(recommendation);
                }
            }

            // Reicht die Auswahl nicht, mit den besten übrigen auffüllen – die Reihenfolge bleibt nach Score
            picked.AddRange(leftovers.Take(limit - picked.Count));
            return picked.OrderByDescending(r => r.Score).ToList();
        }
    }
}
