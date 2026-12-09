using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.LocalRecs.YearInReview
{
    /// <summary>
    /// Abspiel-Journal für den Jahresrückblick: je Benutzer, was wann wie lange lief und ob es zu Ende gesehen wurde.
    /// Jellyfin selbst merkt sich nur das Datum der letzten Wiedergabe. Nur auf dem Server, nach drei Jahren gelöscht;
    /// wer „Suchen und geöffnete Titel merken“ abschaltet oder alles löscht, löscht auch sein Journal.
    /// </summary>
    public class PlayJournal
    {
        /// <summary>Days an entry is kept.</summary>
        public const int RetentionDays = 1100;

        private readonly ILogger<PlayJournal> _logger;
        private readonly string _path;
        private readonly object _lock = new object();
        private JournalFile? _file;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlayJournal"/> class.
        /// </summary>
        /// <param name="logger">Logger instance.</param>
        /// <param name="path">File of the journal.</param>
        public PlayJournal(ILogger<PlayJournal> logger, string path)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _path = path ?? throw new ArgumentNullException(nameof(path));
        }

        /// <summary>
        /// Gets the time (UTC) since which plays are written down, or null if never.
        /// </summary>
        public DateTime? Since
        {
            get
            {
                lock (_lock)
                {
                    return Load().Since;
                }
            }
        }

        /// <summary>
        /// Notes that the journal is running (sets <see cref="Since"/> the first time).
        /// </summary>
        /// <param name="now">Current time (UTC).</param>
        public void Start(DateTime now)
        {
            lock (_lock)
            {
                var file = Load();
                if (file.Since == null)
                {
                    file.Since = now;
                    Save(file);
                }
            }
        }

        /// <summary>
        /// Writes down a play.
        /// </summary>
        /// <param name="userId">The user.</param>
        /// <param name="itemId">The movie or episode.</param>
        /// <param name="startedUtc">When the play started (UTC).</param>
        /// <param name="seconds">Seconds it ran (without pauses).</param>
        /// <param name="completed">Whether it was watched to the end.</param>
        public void Add(Guid userId, Guid itemId, DateTime startedUtc, double seconds, bool completed)
        {
            if (userId == Guid.Empty || itemId == Guid.Empty)
            {
                return;
            }

            lock (_lock)
            {
                var file = Load();
                var key = userId.ToString("N");
                if (!file.Users.TryGetValue(key, out var entries))
                {
                    entries = new List<Entry>();
                    file.Users[key] = entries;
                }

                entries.Add(new Entry { ItemId = itemId, At = startedUtc, Seconds = (int)Math.Round(Math.Max(0, seconds)), Completed = completed });
                var limit = startedUtc.AddDays(-RetentionDays);
                entries.RemoveAll(e => e.At < limit);
                Save(file);
            }
        }

        /// <summary>
        /// Gets the plays of a user in a period.
        /// </summary>
        /// <param name="userId">The user.</param>
        /// <param name="fromUtc">Start (inclusive, UTC).</param>
        /// <param name="toUtc">End (exclusive, UTC).</param>
        /// <returns>Copies of the entries, oldest first.</returns>
        public IReadOnlyList<Entry> Get(Guid userId, DateTime fromUtc, DateTime toUtc)
        {
            lock (_lock)
            {
                return Load().Users.TryGetValue(userId.ToString("N"), out var entries)
                    ? entries.Where(e => e.At >= fromUtc && e.At < toUtc)
                        .OrderBy(e => e.At)
                        .Select(e => new Entry { ItemId = e.ItemId, At = e.At, Seconds = e.Seconds, Completed = e.Completed })
                        .ToList()
                    : Array.Empty<Entry>();
            }
        }

        /// <summary>
        /// Gets the number of entries of a user.
        /// </summary>
        /// <param name="userId">The user.</param>
        /// <returns>The number.</returns>
        public int Count(Guid userId)
        {
            lock (_lock)
            {
                return Load().Users.TryGetValue(userId.ToString("N"), out var entries) ? entries.Count : 0;
            }
        }

        /// <summary>
        /// Deletes the journal of a user.
        /// </summary>
        /// <param name="userId">The user.</param>
        public void Clear(Guid userId)
        {
            lock (_lock)
            {
                var file = Load();
                if (file.Users.Remove(userId.ToString("N")))
                {
                    Save(file);
                }
            }
        }

        private JournalFile Load()
        {
            if (_file != null)
            {
                return _file;
            }

            _file = new JournalFile();
            try
            {
                if (File.Exists(_path) && JsonSerializer.Deserialize<JournalFile>(File.ReadAllText(_path)) is { } loaded)
                {
                    loaded.Users = new Dictionary<string, List<Entry>>(loaded.Users ?? new Dictionary<string, List<Entry>>(), StringComparer.OrdinalIgnoreCase);
                    _file = loaded;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
            {
                _logger.LogWarning("Abspiel-Journal konnte nicht gelesen werden: {Message}", ex.Message);
            }

            return _file;
        }

        // Erst in eine zweite Datei schreiben, dann umbenennen – ein Abbruch mittendrin lässt die alte Datei heil
        private void Save(JournalFile file)
        {
            try
            {
                var directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var temp = _path + ".tmp";
                File.WriteAllText(temp, JsonSerializer.Serialize(file));
                File.Move(temp, _path, true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _logger.LogWarning("Abspiel-Journal konnte nicht gespeichert werden: {Message}", ex.Message);
            }
        }

        /// <summary>
        /// A play.
        /// </summary>
        public sealed class Entry
        {
            /// <summary>Gets or sets the movie or episode.</summary>
            [JsonPropertyName("I")]
            public Guid ItemId { get; set; }

            /// <summary>Gets or sets when the play started (UTC).</summary>
            [JsonPropertyName("A")]
            public DateTime At { get; set; }

            /// <summary>Gets or sets the seconds it ran (0 = unknown).</summary>
            [JsonPropertyName("S")]
            public int Seconds { get; set; }

            /// <summary>Gets or sets a value indicating whether it was watched to the end.</summary>
            [JsonPropertyName("C")]
            public bool Completed { get; set; }
        }

        private sealed class JournalFile
        {
            public DateTime? Since { get; set; }

            public Dictionary<string, List<Entry>> Users { get; set; } = new Dictionary<string, List<Entry>>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
