using System;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.LocalRecs.Behavior;
using Jellyfin.Plugin.LocalRecs.Configuration;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Session;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.LocalRecs.YearInReview
{
    /// <summary>
    /// Schreibt die Wiedergaben von Filmen und Folgen ins Abspiel-Journal (für „Dein Kinojahr“). Nur wenn „Verhalten“ auf
    /// dem Server eingeschaltet ist und der Benutzer es nicht abgeschaltet hat.
    /// </summary>
    public sealed class PlayJournalService : IHostedService
    {
        private readonly ISessionManager _sessionManager;
        private readonly PlayJournal _journal;
        private readonly BehaviorStore _behavior;
        private readonly ILogger<PlayJournalService> _logger;
        private readonly PlayJournalTracker _tracker;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlayJournalService"/> class.
        /// </summary>
        /// <param name="sessionManager">Session manager.</param>
        /// <param name="journal">The journal.</param>
        /// <param name="behavior">Per-user switch for noting behavior.</param>
        /// <param name="logger">Logger.</param>
        public PlayJournalService(ISessionManager sessionManager, PlayJournal journal, BehaviorStore behavior, ILogger<PlayJournalService> logger)
        {
            _sessionManager = sessionManager ?? throw new ArgumentNullException(nameof(sessionManager));
            _journal = journal ?? throw new ArgumentNullException(nameof(journal));
            _behavior = behavior ?? throw new ArgumentNullException(nameof(behavior));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _tracker = new PlayJournalTracker((userId, itemId, started, seconds, completed) =>
            {
                // Hat der Benutzer inzwischen abgeschaltet, wird auch eine laufende Wiedergabe nicht mehr geschrieben
                if (_behavior.IsEnabled(userId))
                {
                    _journal.Add(userId, itemId, started, seconds, completed);
                }
            });
        }

        private static PluginConfiguration Config => Plugin.Instance?.Configuration ?? new PluginConfiguration();

        /// <inheritdoc />
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _sessionManager.PlaybackStart += OnPlaybackProgress;
            _sessionManager.PlaybackProgress += OnPlaybackProgress;
            _sessionManager.PlaybackStopped += OnPlaybackStopped;
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _sessionManager.PlaybackStart -= OnPlaybackProgress;
            _sessionManager.PlaybackProgress -= OnPlaybackProgress;
            _sessionManager.PlaybackStopped -= OnPlaybackStopped;
            _tracker.FlushStale(DateTime.MaxValue);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Writes down sessions that stopped reporting (called before the journal is read).
        /// </summary>
        public void Flush() => _tracker.FlushStale(DateTime.UtcNow);

        private static string SessionKey(PlaybackProgressEventArgs e, Guid userId)
        {
            var session = e.Session?.Id ?? e.DeviceId ?? e.PlaySessionId ?? string.Empty;
            return session + "|" + userId.ToString("N");
        }

        // Nur Filme und Folgen aus den Bibliotheken – kein Live-TV, keine Musik, keine Trailer
        private static Guid? JournalItem(PlaybackProgressEventArgs e) => e.Item is Movie || e.Item is Episode ? e.Item.Id : null;

        private void OnPlaybackProgress(object? sender, PlaybackProgressEventArgs e)
        {
            Handle(e, (key, userId, itemId, now) => _tracker.OnProgress(key, userId, itemId, e.IsPaused, now));
        }

        private void OnPlaybackStopped(object? sender, PlaybackStopEventArgs e)
        {
            Handle(e, (key, userId, itemId, now) => _tracker.OnStopped(key, userId, itemId, e.PlayedToCompletion, now));
        }

        private void Handle(PlaybackProgressEventArgs e, Action<string, Guid, Guid?, DateTime> report)
        {
            try
            {
                if (e.Users == null || !Config.EnableBehaviorSignals)
                {
                    return;
                }

                var now = DateTime.UtcNow;
                _journal.Start(now);
                _tracker.FlushStale(now);
                var itemId = JournalItem(e);
                foreach (var user in e.Users)
                {
                    if (_behavior.IsEnabled(user.Id))
                    {
                        report(SessionKey(e, user.Id), user.Id, itemId, now);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Wiedergabe konnte nicht ins Abspiel-Journal geschrieben werden");
            }
        }
    }
}
