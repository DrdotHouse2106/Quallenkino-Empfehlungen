using System;
using System.Collections.Generic;
using System.Linq;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;

namespace Jellyfin.Plugin.LocalRecs.Services
{
    /// <summary>
    /// Lädt die Personen vieler Titel in wenigen Abfragen statt einer Abfrage je Titel.
    /// </summary>
    public static class PeopleLookup
    {
        private const int ChunkSize = 500;

        /// <summary>
        /// Loads the people of the items in batches.
        /// </summary>
        /// <param name="libraryManager">Library manager.</param>
        /// <param name="itemIds">The items.</param>
        /// <returns>People by item (items without people are missing), or null if the server cannot load them in batches –
        /// then they have to be asked for one by one.</returns>
        public static IReadOnlyDictionary<Guid, IReadOnlyList<PersonInfo>>? Load(ILibraryManager libraryManager, IEnumerable<Guid> itemIds)
        {
            ArgumentNullException.ThrowIfNull(libraryManager);
            ArgumentNullException.ThrowIfNull(itemIds);
            var result = new Dictionary<Guid, IReadOnlyList<PersonInfo>>();
            try
            {
                foreach (var chunk in itemIds.Distinct().Chunk(ChunkSize))
                {
                    var batch = libraryManager.GetPeopleByItems(chunk);
                    if (batch == null)
                    {
                        return null;
                    }

                    foreach (var (id, people) in batch)
                    {
                        result[id] = people;
                    }
                }
            }
            catch (Exception ex) when (ex is NotImplementedException || ex is NotSupportedException || ex is MissingMethodException)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// Gets the people of one item: from the batch if there is one, otherwise with a query of its own.
        /// </summary>
        /// <param name="libraryManager">Library manager.</param>
        /// <param name="batch">Result of <see cref="Load"/>, or null.</param>
        /// <param name="itemId">The item.</param>
        /// <returns>The people.</returns>
        public static IReadOnlyList<PersonInfo> Get(ILibraryManager libraryManager, IReadOnlyDictionary<Guid, IReadOnlyList<PersonInfo>>? batch, Guid itemId)
        {
            ArgumentNullException.ThrowIfNull(libraryManager);
            if (batch != null)
            {
                return batch.TryGetValue(itemId, out var people) ? people : Array.Empty<PersonInfo>();
            }

            return libraryManager.GetPeople(new InternalPeopleQuery { ItemId = itemId }) ?? (IReadOnlyList<PersonInfo>)Array.Empty<PersonInfo>();
        }
    }
}
