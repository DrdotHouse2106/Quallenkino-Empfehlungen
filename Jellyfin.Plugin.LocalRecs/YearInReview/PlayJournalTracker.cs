using System;
using System.Collections.Generic;
using System.Linq;

namespace Jellyfin.Plugin.LocalRecs.YearInReview
{
    /// <summary>
    /// Macht aus den Wiedergabe-Meldungen der Clients Journal-Einträge: zählt je Sitzung die gelaufene Zeit (ohne Pausen
    /// und ohne Lücken, in denen sich der Client nicht gemeldet hat) und schreibt beim Ende oder Titelwechsel einen Eintrag.
    /// </summary>
    public class PlayJournalTracker
    {
        /// <summary>Shorter plays that were not finished are not written down.</summary>
        public const int MinSeconds = 60;

        /// <summary>Longest gap between two playback reports that still counts as playing.</summary>
        public static readonly TimeSpan MaxGap = TimeSpan.FromMinutes(5);

        private readonly Action<Guid, Guid, DateTime, double, bool> _write;
        private readonly Dictionary<string, SessionState> _sessions = new Dictionary<string, SessionState>();
        private readonly object _lock = new object();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlayJournalTracker"/> class.
        /// </summary>
        /// <param name="write">Writes an entry: user, item, start (UTC), seconds, finished.</param>
        public PlayJournalTracker(Action<Guid, Guid, DateTime, double, bool> write)
        {
            _write = write ?? throw new ArgumentNullException(nameof(write));
        }

        /// <summary>
        /// Handles a playback start or progress report.
        /// </summary>
        /// <param name="sessionKey">Key of the playback session (session + user).</param>
        /// <param name="userId">The user.</param>
        /// <param name="itemId">The movie or episode, or null if something else is playing.</param>
        /// <param name="isPaused">Whether playback is paused.</param>
        /// <param name="now">Time of the report (UTC).</param>
        public void OnProgress(string sessionKey, Guid userId, Guid? itemId, bool isPaused, DateTime now)
        {
            lock (_lock)
            {
                if (_sessions.TryGetValue(sessionKey, out var state))
                {
                    CountElapsed(state, now);
                    if (state.ItemId != itemId)
                    {
                        // Nächster Titel in derselben Sitzung, ohne dass ein Ende gemeldet wurde
                        Write(state, false);
                        _sessions.Remove(sessionKey);
                        state = null;
                    }
                }

                if (itemId == null || itemId == Guid.Empty)
                {
                    return;
                }

                state ??= _sessions[sessionKey] = new SessionState(userId, itemId.Value, now);
                state.IsPaused = isPaused;
                state.LastReport = now;
            }
        }

        /// <summary>
        /// Handles a playback stop report.
        /// </summary>
        /// <param name="sessionKey">Key of the playback session.</param>
        /// <param name="userId">The user.</param>
        /// <param name="itemId">The movie or episode, or null.</param>
        /// <param name="completed">Whether Jellyfin counts the item as watched to the end.</param>
        /// <param name="now">Time of the report (UTC).</param>
        public void OnStopped(string sessionKey, Guid userId, Guid? itemId, bool completed, DateTime now)
        {
            lock (_lock)
            {
                if (_sessions.Remove(sessionKey, out var state))
                {
                    CountElapsed(state, now);
                    if (itemId == null || state.ItemId == itemId)
                    {
                        Write(state, completed);
                        return;
                    }

                    Write(state, false);
                }

                // Ende ohne bekannten Anfang (z. B. Server mitten in der Wiedergabe neu gestartet): Dauer unbekannt
                if (completed && itemId != null && itemId != Guid.Empty)
                {
                    _write(userId, itemId.Value, now, 0, true);
                }
            }
        }

        /// <summary>
        /// Writes and forgets sessions that have not reported for longer than <see cref="MaxGap"/> (e.g. the client crashed).
        /// </summary>
        /// <param name="now">Current time (UTC); <see cref="DateTime.MaxValue"/> for all sessions (shutdown).</param>
        public void FlushStale(DateTime now)
        {
            lock (_lock)
            {
                foreach (var key in _sessions.Where(kv => now - kv.Value.LastReport > MaxGap).Select(kv => kv.Key).ToList())
                {
                    Write(_sessions[key], false);
                    _sessions.Remove(key);
                }
            }
        }

        private static void CountElapsed(SessionState state, DateTime now)
        {
            var elapsed = now - state.LastReport;
            if (!state.IsPaused && elapsed > TimeSpan.Zero && elapsed <= MaxGap)
            {
                state.Seconds += elapsed.TotalSeconds;
            }
        }

        private void Write(SessionState state, bool completed)
        {
            if (completed || state.Seconds >= MinSeconds)
            {
                _write(state.UserId, state.ItemId, state.Started, state.Seconds, completed);
            }
        }

        private sealed class SessionState
        {
            public SessionState(Guid userId, Guid itemId, DateTime started)
            {
                UserId = userId;
                ItemId = itemId;
                Started = started;
                LastReport = started;
            }

            public Guid UserId { get; }

            public Guid ItemId { get; }

            public DateTime Started { get; }

            public double Seconds { get; set; }

            public bool IsPaused { get; set; }

            public DateTime LastReport { get; set; }
        }
    }
}
