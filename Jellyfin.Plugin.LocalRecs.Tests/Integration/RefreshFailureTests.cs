using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.LocalRecs.ScheduledTasks;
using Jellyfin.Plugin.LocalRecs.Services;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Library;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Jellyfin.Plugin.LocalRecs.Tests.Integration
{
    /// <summary>
    /// Ein Fehler bei einem Benutzer darf dessen Empfehlungen nicht leeren: der letzte gute Stand bleibt, und der Lauf
    /// meldet den Benutzer als fehlgeschlagen.
    /// </summary>
    [Trait("Category", "Integration")]
    public sealed class RefreshFailureTests : IDisposable
    {
        private readonly string _tempDir = Path.Combine(Path.GetTempPath(), "localrecs-tests-" + Guid.NewGuid().ToString("N"));
        private readonly Mock<IUserManager> _userManager = new Mock<IUserManager>();
        private readonly Mock<ILibraryManager> _libraryManager = new Mock<ILibraryManager>();
        private readonly Mock<IUserDataManager> _userDataManager = new Mock<IUserDataManager>();
        private readonly User _anna = new User("Anna", "Default", "Default") { Id = Guid.NewGuid() };
        private readonly User _ben = new User("Ben", "Default", "Default") { Id = Guid.NewGuid() };
        private readonly List<BaseItem> _movies;
        private readonly RecommendationStore _store;
        private readonly ListLogger _log = new ListLogger();

        public RefreshFailureTests()
        {
            _movies = Enumerable.Range(1, 4)
                .Select(i => (BaseItem)new Movie { Id = Guid.NewGuid(), Name = "Film " + i, Genres = new[] { "Drama" }, CommunityRating = 6 + i })
                .ToList();
            _libraryManager
                .Setup(m => m.GetItemList(It.Is<InternalItemsQuery>(q => q.IncludeItemTypes.Contains(BaseItemKind.Movie))))
                .Returns(_movies);
            _libraryManager
                .Setup(m => m.GetItemList(It.Is<InternalItemsQuery>(q => !q.IncludeItemTypes.Contains(BaseItemKind.Movie))))
                .Returns(new List<BaseItem>());
            _libraryManager.Setup(m => m.GetPeople(It.IsAny<InternalPeopleQuery>())).Returns(new List<PersonInfo>());
            foreach (var movie in _movies)
            {
                _libraryManager.Setup(m => m.GetItemById(movie.Id)).Returns(movie);
            }

            _userManager.Setup(m => m.GetUsers()).Returns(new[] { _anna, _ben });
            _userManager.Setup(m => m.GetUserById(_anna.Id)).Returns(_anna);
            _store = new RecommendationStore(NullLogger<RecommendationStore>.Instance, Path.Combine(_tempDir, "recommendations.json"));
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, true);
            }
        }

        [Fact]
        public async Task FailedUser_KeepsLastGoodRecommendations_AndIsReported()
        {
            // Bens Verlauf lässt sich nicht lesen
            _userManager.Setup(m => m.GetUserById(_ben.Id)).Throws(new InvalidOperationException("Datenbank gesperrt"));
            var bensMovie = Guid.NewGuid();
            var bensSeries = Guid.NewGuid();
            _store.ReplaceAll(new Dictionary<Guid, UserRecommendations>
            {
                [_anna.Id] = new UserRecommendations { Movies = new[] { Guid.NewGuid() } },
                [_ben.Id] = new UserRecommendations { Movies = new[] { bensMovie }, Series = new[] { bensSeries } }
            });

            await CreateTask().ExecuteAsync(new Progress<double>(), CancellationToken.None);

            _store.Get(_ben.Id)!.Movies.Should().Equal(new[] { bensMovie }, "der letzte gute Stand bleibt");
            _store.Get(_ben.Id)!.Series.Should().Equal(bensSeries);
            _store.Get(_anna.Id)!.Movies.Should().BeSubsetOf(_movies.Select(m => m.Id)).And.NotBeEmpty("Anna bekommt neue Empfehlungen");
            _log.Warnings.Should().ContainSingle(w => w.Contains("Ben", StringComparison.Ordinal) && !w.Contains("Anna", StringComparison.Ordinal));

            // Auch nach einem Neustart noch da
            var reloaded = new RecommendationStore(NullLogger<RecommendationStore>.Instance, Path.Combine(_tempDir, "recommendations.json"));
            reloaded.Get(_ben.Id)!.Movies.Should().Equal(bensMovie);
        }

        [Fact]
        public async Task FailedUser_WithoutEarlierRecommendations_GetsNone()
        {
            _userManager.Setup(m => m.GetUserById(_ben.Id)).Throws(new InvalidOperationException("Datenbank gesperrt"));

            await CreateTask().ExecuteAsync(new Progress<double>(), CancellationToken.None);

            _store.Get(_ben.Id).Should().BeNull();
            _store.Get(_anna.Id).Should().NotBeNull();
        }

        [Fact]
        public async Task DisabledUser_IsNotComputed_AndKeepsTheLastState()
        {
            Jellyfin.Data.UserEntityExtensions.SetPermission(_ben, Jellyfin.Database.Implementations.Enums.PermissionKind.IsDisabled, true);
            var bensMovie = Guid.NewGuid();
            _store.ReplaceAll(new Dictionary<Guid, UserRecommendations> { [_ben.Id] = new UserRecommendations { Movies = new[] { bensMovie } } });

            await CreateTask().ExecuteAsync(new Progress<double>(), CancellationToken.None);

            _userManager.Verify(m => m.GetUserById(_ben.Id), Times.Never, "für deaktivierte Benutzer wird nichts berechnet");
            _store.Get(_ben.Id)!.Movies.Should().Equal(bensMovie);
            _store.Get(_anna.Id).Should().NotBeNull();
            _log.Warnings.Should().BeEmpty("ein deaktivierter Benutzer ist kein Fehler");
        }

        [Fact]
        public async Task AllUsersFine_NoWarning_AndRemovedUsersDisappear()
        {
            _userManager.Setup(m => m.GetUserById(_ben.Id)).Returns(_ben);
            var gone = Guid.NewGuid();
            _store.ReplaceAll(new Dictionary<Guid, UserRecommendations> { [gone] = new UserRecommendations { Movies = new[] { Guid.NewGuid() } } });

            await CreateTask().ExecuteAsync(new Progress<double>(), CancellationToken.None);

            _log.Warnings.Should().BeEmpty();
            _store.Get(gone).Should().BeNull("gelöschte Benutzer werden nicht aufbewahrt");
            _store.UserCount.Should().Be(2);
        }

        [Fact]
        public void ReplaceAll_KeepsOnlyNamedUsers()
        {
            var kept = Guid.NewGuid();
            var dropped = Guid.NewGuid();
            var fresh = Guid.NewGuid();
            var old = new UserRecommendations { Movies = new[] { Guid.NewGuid() } };
            _store.ReplaceAll(new Dictionary<Guid, UserRecommendations> { [kept] = old, [dropped] = new UserRecommendations() });

            _store.ReplaceAll(new Dictionary<Guid, UserRecommendations> { [fresh] = new UserRecommendations() }, new[] { kept, Guid.NewGuid() });

            _store.Get(kept).Should().BeSameAs(old);
            _store.Get(dropped).Should().BeNull();
            _store.Get(fresh).Should().NotBeNull();
            _store.UserCount.Should().Be(2);
        }

        private RecommendationRefreshTask CreateTask()
        {
            var refresh = new RecommendationRefreshService(
                NullLogger<RecommendationRefreshService>.Instance,
                new LibraryAnalysisService(_libraryManager.Object, NullLogger<LibraryAnalysisService>.Instance),
                new VocabularyBuilder(NullLogger<VocabularyBuilder>.Instance),
                new EmbeddingService(NullLogger<EmbeddingService>.Instance),
                new UserProfileService(_userDataManager.Object, _userManager.Object, _libraryManager.Object, NullLogger<UserProfileService>.Instance),
                new RecommendationEngine(_userDataManager.Object, _userManager.Object, _libraryManager.Object, NullLogger<RecommendationEngine>.Instance));
            return new RecommendationRefreshTask(
                _log,
                _userManager.Object,
                refresh,
                _store,
                new FeedbackStore(NullLogger<FeedbackStore>.Instance, Path.Combine(_tempDir, "feedback.json")),
                _libraryManager.Object);
        }

        private sealed class ListLogger : ILogger<RecommendationRefreshTask>
        {
            public List<string> Warnings { get; } = new List<string>();

            public IDisposable? BeginScope<TState>(TState state)
                where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (logLevel == LogLevel.Warning)
                {
                    Warnings.Add(formatter(state, exception));
                }
            }
        }
    }
}
