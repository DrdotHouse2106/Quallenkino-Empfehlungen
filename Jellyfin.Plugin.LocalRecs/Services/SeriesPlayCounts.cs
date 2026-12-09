using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Library;

namespace Jellyfin.Plugin.LocalRecs.Services
{
    /// <summary>
    /// Played and total episodes of many series in one query instead of one query per series.
    /// </summary>
    public static class SeriesPlayCounts
    {
        /// <summary>
        /// Loads the counts for the given series.
        /// </summary>
        /// <param name="libraryManager">Library manager.</param>
        /// <param name="user">The user (access and played state).</param>
        /// <param name="seriesIds">The series.</param>
        /// <returns>Counts by series (a series without episodes is missing), or null if the server cannot tell –
        /// then every series has to be asked for on its own.</returns>
        public static IReadOnlyDictionary<Guid, (int Played, int Total)>? Load(ILibraryManager libraryManager, User user, IEnumerable<Guid> seriesIds)
        {
            ArgumentNullException.ThrowIfNull(libraryManager);
            ArgumentNullException.ThrowIfNull(seriesIds);
            var ids = seriesIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<Guid, (int Played, int Total)>();
            }

            try
            {
                return libraryManager.GetPlayedAndTotalCountBatch(ids, user);
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is NotSupportedException || ex is NotImplementedException)
            {
                return null;
            }
        }

        /// <summary>
        /// Whether at least one episode of the series is played.
        /// </summary>
        /// <param name="counts">Result of <see cref="Load"/>.</param>
        /// <param name="seriesId">The series.</param>
        /// <returns>True if an episode is played.</returns>
        public static bool AnyPlayed(IReadOnlyDictionary<Guid, (int Played, int Total)> counts, Guid seriesId)
        {
            ArgumentNullException.ThrowIfNull(counts);
            return counts.TryGetValue(seriesId, out var count) && count.Played > 0;
        }
    }
}
