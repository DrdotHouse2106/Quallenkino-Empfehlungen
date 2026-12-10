using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FluentAssertions;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.LocalRecs.YearInReview;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Jellyfin.Plugin.LocalRecs.Tests.Unit
{
    /// <summary>
    /// Tests für „Dein Kinojahr“: Rechenlogik, Abspiel-Journal und das Zusammenführen von Journal und Näherung.
    /// </summary>
    public sealed class YearInReviewTests : IDisposable
    {
        private static readonly DateTime Start = new DateTime(2026, 12, 9, 19, 0, 0, DateTimeKind.Utc);
        private readonly string _tempDir = Path.Combine(Path.GetTempPath(), "localrecs-tests-" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, true);
            }
        }

        // ---------------------------------------------------------------- Rechenlogik

        [Fact]
        public void TooFewTitles_NotAvailable_AndNoNumbers()
        {
            var plays = Enumerable.Range(1, 4).Select(i => Movie("Film " + i, new DateTime(2026, 3, i), 100)).ToList();

            var result = YearInReviewCalculator.Compute(2026, plays);

            result.Year.Should().Be(2026);
            result.Available.Should().BeFalse();
            result.Hours.Should().BeNull();
            result.TopItems.Should().BeNull();
            JsonSerializer.Serialize(result).Should().Be("{\"year\":2026,\"available\":false}", "Felder ohne Wert fehlen");
        }

        [Fact]
        public void Counts_Hours_AndOtherYearsIgnored()
        {
            var series = Guid.NewGuid();
            var plays = new List<YearPlay>
            {
                Movie("Heat", new DateTime(2026, 1, 2, 20, 0, 0), 170),
                Movie("Alien", new DateTime(2026, 2, 1), 117),
                Episode(series, "Dark", new DateTime(2026, 2, 2), 50),
                Episode(series, "Dark", new DateTime(2026, 2, 3), 50),
                Episode(Guid.NewGuid(), "Lost", new DateTime(2026, 5, 1), 43),
                Movie("Vorjahr", new DateTime(2025, 12, 31, 23, 0, 0), 500),
                Movie("Folgejahr", new DateTime(2027, 1, 1), 500)
            };

            var result = YearInReviewCalculator.Compute(2026, plays);

            result.Available.Should().BeTrue();
            result.Movies.Should().Be(2);
            result.Episodes.Should().Be(3);
            result.Series.Should().Be(2);
            result.Hours.Should().Be(Math.Round((170 + 117 + 50 + 50 + 43) / 60.0, 1));
            result.FirstItem!.Name.Should().Be("Heat");
            result.FirstItem.Type.Should().Be("Movie");
            result.FirstItem.Date.Should().Be("2026-01-02");
        }

        [Fact]
        public void TopItems_ByMinutes_SeriesCountEpisodes_RewatchCountsPlays()
        {
            var dark = Guid.NewGuid();
            var heat = Movie("Heat", new DateTime(2026, 1, 2), 170);
            var plays = new List<YearPlay>
            {
                heat,
                Replay(heat, new DateTime(2026, 6, 1), 170),
                Episode(dark, "Dark", new DateTime(2026, 2, 2), 50),
                Episode(dark, "Dark", new DateTime(2026, 2, 3), 50),
                Episode(dark, "Dark", new DateTime(2026, 2, 4), 50),
                Movie("Alien", new DateTime(2026, 3, 1), 117)
            };

            var result = YearInReviewCalculator.Compute(2026, plays);

            result.TopItems!.Select(i => (i.Name, i.Type, i.Count, i.Minutes)).Should().Equal(
                ("Heat", "Movie", 2, 340),
                ("Dark", "Series", 3, 150),
                ("Alien", "Movie", 1, 117));
            result.TopItems![1].Id.Should().Be(dark.ToString("N"));
            result.Movies.Should().Be(2, "zweimal derselbe Film ist ein Film");
        }

        [Fact]
        public void StoppedPlays_AddTime_ButDoNotCountAsWatched()
        {
            var plays = Enumerable.Range(1, 5).Select(i => Movie("Film " + i, new DateTime(2026, 3, i), 100)).ToList();
            var stopped = Movie("Abgebrochen", new DateTime(2026, 3, 10), 30);
            stopped.Watched = false;
            plays.Add(stopped);
            var half = Replay(plays[0], new DateTime(2026, 3, 11), 40);
            half.Watched = false;
            plays.Add(half);

            var result = YearInReviewCalculator.Compute(2026, plays);

            result.Movies.Should().Be(5);
            result.Hours.Should().Be(Math.Round(570 / 60.0, 1));
            result.TopItems.Should().NotContain(i => i.Name == "Abgebrochen");
            result.TopItems![0].Should().BeEquivalentTo(new { Name = "Film 1", Count = 1, Minutes = 140 });
        }

        [Fact]
        public void Genres_AndPeople_CountOncePerTitle()
        {
            var dark = Guid.NewGuid();
            var plays = new List<YearPlay>
            {
                Movie("A", new DateTime(2026, 1, 1), 100, new[] { "Krimi", "Drama" }, new[] { "Anna", "Ben" }),
                Movie("B", new DateTime(2026, 1, 2), 100, new[] { "krimi" }, new[] { "Anna" }),
                Episode(dark, "Dark", new DateTime(2026, 1, 3), 50, new[] { "Krimi", "Mystery" }, new[] { "Anna", "Cem" }),
                Episode(dark, "Dark", new DateTime(2026, 1, 4), 50, new[] { "Krimi", "Mystery" }, new[] { "Anna", "Cem" }),
                Movie("C", new DateTime(2026, 1, 5), 100, new[] { "Drama" }, new[] { "Ben", " " })
            };

            var result = YearInReviewCalculator.Compute(2026, plays);

            result.TopGenres!.Select(g => (g.Name, g.Count)).Should().Equal(("Krimi", 3), ("Drama", 2), ("Mystery", 1));
            result.TopPeople!.Select(p => (p.Name, p.Count)).Should().Equal(("Anna", 3), ("Ben", 2));
        }

        [Fact]
        public void NoPeople_FieldIsMissing()
        {
            var plays = Enumerable.Range(1, 5).Select(i => Movie("Film " + i, new DateTime(2026, 3, i), 100)).ToList();

            var result = YearInReviewCalculator.Compute(2026, plays);

            result.TopPeople.Should().BeNull();
            JsonSerializer.Serialize(result).Should().NotContain("topPeople").And.Contain("\"longestStreakDays\":5").And.Contain("\"busiestMonth\":3");
        }

        [Fact]
        public void BusiestMonth_ByMinutes_AndLongestStreak()
        {
            var plays = new List<YearPlay>
            {
                Movie("A", new DateTime(2026, 3, 1), 60),
                Movie("B", new DateTime(2026, 3, 2), 60),
                Movie("C", new DateTime(2026, 3, 3), 60),
                Movie("D", new DateTime(2026, 7, 10), 200),
                Movie("E", new DateTime(2026, 7, 11, 23, 59, 0), 100),
                Movie("F", new DateTime(2026, 7, 13), 10)
            };

            var result = YearInReviewCalculator.Compute(2026, plays);

            result.BusiestMonth.Should().Be(7);
            result.LongestStreakDays.Should().Be(3);
        }

        [Fact]
        public void LongestStreak_Works()
        {
            DateOnly D(int month, int day) => new DateOnly(2026, month, day);

            YearInReviewCalculator.LongestStreak(Array.Empty<DateOnly>()).Should().Be(0);
            YearInReviewCalculator.LongestStreak(new[] { D(1, 5) }).Should().Be(1);
            YearInReviewCalculator.LongestStreak(new[] { D(3, 1), D(2, 28), D(2, 27), D(2, 27), D(5, 1), D(5, 2) }).Should().Be(3, "über den Monatswechsel, doppelte Tage zählen einmal");
        }

        [Theory]
        [InlineData(2026, 12, 9, 2026)]
        [InlineData(2027, 1, 31, 2026)]
        [InlineData(2027, 2, 1, 2027)]
        public void DefaultYear_InJanuaryThePreviousYear(int year, int month, int day, int expected)
        {
            YearInReviewService.DefaultYear(new DateTime(year, month, day)).Should().Be(expected);
        }

        [Fact]
        public void MarkedMinutes_MoreThanThreeTitlesInOneMinute()
        {
            var at = new DateTime(2026, 9, 13, 20, 34, 0, DateTimeKind.Utc);
            var dates = Enumerable.Range(0, 4).Select(i => at.AddSeconds(i * 10))
                .Concat(Enumerable.Range(0, 3).Select(i => at.AddMinutes(5).AddSeconds(i)))
                .Append(at.AddHours(2));

            YearInReviewService.MarkedMinutes(dates).Should().Equal(at);
        }

        [Fact]
        public void Basis_SaysWhereTheNumbersComeFrom()
        {
            var yearStart = new DateTime(2026, 12, 31, 23, 0, 0, DateTimeKind.Utc);

            YearInReviewService.Basis(0, Start, yearStart).Should().Be("lastPlayed", "keine Journal-Einträge im Jahr");
            YearInReviewService.Basis(5, null, yearStart).Should().Be("lastPlayed");
            YearInReviewService.Basis(5, yearStart.AddDays(10), yearStart).Should().Be("mixed");
            YearInReviewService.Basis(5, Start, yearStart).Should().Be("journal");
        }

        // ---------------------------------------------------------------- Abspiel-Journal

        [Fact]
        public void Tracker_CountsPlayedTime_WithoutPausesAndGaps()
        {
            var written = new List<(Guid User, Guid Item, DateTime Started, double Seconds, bool Completed)>();
            var tracker = new PlayJournalTracker((u, i, at, s, c) => written.Add((u, i, at, s, c)));
            var user = Guid.NewGuid();
            var item = Guid.NewGuid();

            tracker.OnProgress("s", user, item, false, Start);
            tracker.OnProgress("s", user, item, false, Start.AddSeconds(60));
            tracker.OnProgress("s", user, item, true, Start.AddSeconds(120)); // ab hier Pause
            tracker.OnProgress("s", user, item, false, Start.AddSeconds(300)); // Pause zählt nicht
            tracker.OnProgress("s", user, item, false, Start.AddSeconds(360));
            tracker.OnProgress("s", user, item, false, Start.AddMinutes(30)); // Lücke über 5 Minuten zählt nicht
            tracker.OnStopped("s", user, item, true, Start.AddMinutes(31));

            written.Should().ContainSingle().Which.Should().Be((user, item, Start, 240.0, true));
        }

        [Fact]
        public void Tracker_ShortUnfinishedPlays_AreNotWritten()
        {
            var written = new List<double>();
            var tracker = new PlayJournalTracker((u, i, at, s, c) => written.Add(s));
            var user = Guid.NewGuid();

            tracker.OnProgress("s", user, Guid.NewGuid(), false, Start);
            tracker.OnStopped("s", user, null, false, Start.AddSeconds(30));
            written.Should().BeEmpty("unter einer Minute und nicht zu Ende");

            tracker.OnProgress("s", user, Guid.NewGuid(), false, Start);
            tracker.OnStopped("s", user, null, true, Start.AddSeconds(30));
            written.Should().Equal(30.0);
        }

        [Fact]
        public void Tracker_NextItemInSameSession_StaleSessions_AndStopWithoutStart()
        {
            var written = new List<(Guid Item, double Seconds, bool Completed)>();
            var tracker = new PlayJournalTracker((u, i, at, s, c) => written.Add((i, s, c)));
            var user = Guid.NewGuid();
            var first = Guid.NewGuid();
            var second = Guid.NewGuid();
            var third = Guid.NewGuid();

            tracker.OnProgress("s", user, first, false, Start);
            tracker.OnProgress("s", user, first, false, Start.AddSeconds(90));
            tracker.OnProgress("s", user, second, false, Start.AddSeconds(100)); // nächster Titel ohne Ende-Meldung
            tracker.OnProgress("s", user, second, false, Start.AddSeconds(220));
            tracker.FlushStale(Start.AddSeconds(300));
            written.Should().Equal((first, 100.0, false));

            tracker.FlushStale(Start.AddMinutes(20)); // Client meldet sich nicht mehr
            written.Should().Equal((first, 100.0, false), (second, 120.0, false));

            tracker.OnStopped("x", user, third, true, Start.AddHours(1)); // Anfang nie gesehen
            tracker.OnStopped("y", user, third, false, Start.AddHours(1));
            tracker.OnProgress("z", user, null, false, Start.AddHours(1)); // kein Film, keine Folge
            tracker.FlushStale(DateTime.MaxValue);
            written.Should().Equal((first, 100.0, false), (second, 120.0, false), (third, 0.0, true));
        }

        [Fact]
        public void Journal_KeepsEntriesPerUser_AcrossRestart_AndDeletes()
        {
            var path = Path.Combine(_tempDir, "abspiel-journal.json");
            var journal = new PlayJournal(NullLogger<PlayJournal>.Instance, path);
            var anna = Guid.NewGuid();
            var ben = Guid.NewGuid();
            var item = Guid.NewGuid();
            journal.Since.Should().BeNull();

            journal.Start(Start);
            journal.Start(Start.AddDays(3));
            journal.Add(anna, item, Start.AddHours(1), 5400.4, true);
            journal.Add(anna, item, Start.AddDays(40), 100, false);
            journal.Add(ben, item, Start.AddHours(2), 60, false);
            journal.Add(Guid.Empty, item, Start, 60, false);

            var reloaded = new PlayJournal(NullLogger<PlayJournal>.Instance, path);
            reloaded.Since.Should().Be(Start);
            reloaded.Count(anna).Should().Be(2);
            reloaded.Get(anna, Start, Start.AddDays(1)).Should().ContainSingle().Which.Should().BeEquivalentTo(new { ItemId = item, At = Start.AddHours(1), Seconds = 5400, Completed = true });
            reloaded.Get(ben, Start.AddDays(1), Start.AddDays(2)).Should().BeEmpty();
            File.Exists(path + ".tmp").Should().BeFalse();

            reloaded.Clear(anna);
            new PlayJournal(NullLogger<PlayJournal>.Instance, path).Count(anna).Should().Be(0);
            new PlayJournal(NullLogger<PlayJournal>.Instance, path).Count(ben).Should().Be(1);
        }

        [Fact]
        public void Journal_DropsOldEntries_AndSurvivesBrokenFile()
        {
            Directory.CreateDirectory(_tempDir);
            var path = Path.Combine(_tempDir, "kaputt.json");
            File.WriteAllText(path, "{ kein json");
            var journal = new PlayJournal(NullLogger<PlayJournal>.Instance, path);
            var user = Guid.NewGuid();

            journal.Add(user, Guid.NewGuid(), Start.AddDays(-PlayJournal.RetentionDays - 1), 600, true);
            journal.Add(user, Guid.NewGuid(), Start, 600, true);

            journal.Count(user).Should().Be(1);
        }

        // ---------------------------------------------------------------- Journal und Näherung zusammen

        [Fact]
        public void Service_UsesJournalWhereItHasEntries_OtherwiseLastPlayed_OnlyVisibleTitles()
        {
            var user = new User("Anna", "Default", "Default") { Id = Guid.NewGuid() };
            var library = new Mock<ILibraryManager>();
            var userData = new Mock<IUserDataManager>();
            var journal = new PlayJournal(NullLogger<PlayJournal>.Instance, Path.Combine(_tempDir, "abspiel-journal.json"));
            var played = new List<BaseItem>();

            BaseItem Add<T>(string name, int minutes, DateTime? lastPlayed, bool visible = true)
                where T : BaseItem
            {
                var mock = new Mock<T>();
                mock.Object.Id = Guid.NewGuid();
                mock.SetupGet(i => i.Name).Returns(name);
                mock.Object.RunTimeTicks = TimeSpan.FromMinutes(minutes).Ticks;
                mock.Object.Genres = new[] { "Drama" };
                mock.Setup(i => i.IsVisibleStandalone(user)).Returns(visible);
                library.Setup(m => m.GetItemById(mock.Object.Id)).Returns(mock.Object);
                userData.Setup(m => m.GetUserData(user, mock.Object)).Returns(new UserItemData { Key = name, Played = lastPlayed != null, LastPlayedDate = lastPlayed });
                if (lastPlayed != null && visible)
                {
                    played.Add(mock.Object);
                }

                return mock.Object;
            }

            var march = new DateTime(2026, 3, 10, 20, 0, 0, DateTimeKind.Utc);
            var approx = Enumerable.Range(1, 4).Select(i => Add<Movie>("Näherung " + i, 100, march.AddDays(i))).ToList();
            var lastYear = Add<Movie>("Vorjahr", 100, new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc));
            var rewatched = Add<Movie>("Zweimal", 120, Start.AddDays(2));
            var onlyStarted = Add<Movie>("Angefangen", 90, null);
            var markedByHand = Add<Movie>("Von Hand", 90, Start.AddDays(4));
            var hidden = Add<Movie>("Gesperrt", 90, Start, visible: false);
            library.Setup(m => m.GetItemList(It.IsAny<InternalItemsQuery>()))
                .Returns((InternalItemsQuery q) => played.OrderByDescending(i => userData.Object.GetUserData(user, i)!.LastPlayedDate).Skip(q.StartIndex ?? 0).Take(q.Limit ?? 1000).ToList());
            library.Setup(m => m.GetPeople(It.IsAny<InternalPeopleQuery>())).Returns(new List<PersonInfo>());

            journal.Start(Start);
            journal.Add(user.Id, rewatched.Id, Start.AddDays(1), 110 * 60, true);
            journal.Add(user.Id, rewatched.Id, Start.AddDays(2), 115 * 60, true);
            journal.Add(user.Id, onlyStarted.Id, Start.AddDays(3), 20 * 60, false);
            journal.Add(user.Id, markedByHand.Id, Start.AddDays(3), 30 * 60, false);
            journal.Add(user.Id, hidden.Id, Start, 80 * 60, true);
            journal.Add(Guid.NewGuid(), approx[0].Id, Start, 80 * 60, true); // anderer Benutzer

            var service = new YearInReviewService(library.Object, userData.Object, journal, NullLogger<YearInReviewService>.Instance);
            var result = service.Get(user, 2026, 0);

            result.Available.Should().BeTrue();
            result.Basis.Should().Be("mixed");
            result.JournalSince.Should().Be("2026-12-09");
            result.Movies.Should().Be(6, "vier aus der Näherung, „Zweimal“ und „Von Hand“; „Angefangen“, „Gesperrt“ und „Vorjahr“ nicht");
            result.Hours.Should().Be(Math.Round((400 + 110 + 115 + 20 + 30) / 60.0, 1));
            result.TopItems![0].Should().BeEquivalentTo(new { Name = "Zweimal", Count = 2, Minutes = 225 });
            result.TopItems.Should().NotContain(i => i.Name == "Gesperrt" || i.Name == "Vorjahr" || i.Name == "Angefangen");
            result.TopItems.Should().Contain(i => i.Name == "Von Hand" && i.Count == 1 && i.Minutes == 30);
            result.FirstItem!.Name.Should().Be("Näherung 1");
            result.BusiestMonth.Should().Be(3);

            service.Get(user, 2025, 0).Should().BeEquivalentTo(new { Year = 2025, Available = false, Basis = "lastPlayed" });
            service.Get(user, 2999, 0).Available.Should().BeFalse();
            service.Get(user, 1999, 0).Available.Should().BeFalse();
        }

        [Fact]
        public void Service_EpisodesCountForTheirSeries_WithActorsOfTheSeries()
        {
            var user = new User("Anna", "Default", "Default") { Id = Guid.NewGuid() };
            var library = new Mock<ILibraryManager>();
            var userData = new Mock<IUserDataManager>();
            var journal = new PlayJournal(NullLogger<PlayJournal>.Instance, Path.Combine(_tempDir, "abspiel-journal.json"));
            var series = new Mock<Series>();
            series.Object.Id = Guid.NewGuid();
            series.SetupGet(s => s.Name).Returns("Dark");
            series.Object.Genres = new[] { "Mystery" };
            series.Setup(s => s.IsVisibleStandalone(user)).Returns(true);
            library.Setup(m => m.GetItemById(series.Object.Id)).Returns(series.Object);
            var day = new DateTime(2026, 5, 1, 18, 0, 0, DateTimeKind.Utc);
            var episodes = Enumerable.Range(1, 6).Select(i =>
            {
                var episode = new Episode { Id = Guid.NewGuid(), Name = "Folge " + i, SeriesId = series.Object.Id, SeriesName = "Dark", RunTimeTicks = TimeSpan.FromMinutes(50).Ticks };
                userData.Setup(m => m.GetUserData(user, episode)).Returns(new UserItemData { Key = episode.Name, Played = true, LastPlayedDate = day.AddDays(i) });
                return (BaseItem)episode;
            }).ToList();
            library.Setup(m => m.GetItemList(It.IsAny<InternalItemsQuery>())).Returns(episodes);
            library.Setup(m => m.GetPeople(It.Is<InternalPeopleQuery>(q => q.ItemId == series.Object.Id))).Returns(new List<PersonInfo>
            {
                new PersonInfo { Name = "Louis Hofmann", Type = Jellyfin.Data.Enums.PersonKind.Actor },
                new PersonInfo { Name = "Baran bo Odar", Type = Jellyfin.Data.Enums.PersonKind.Director }
            });

            var result = new YearInReviewService(library.Object, userData.Object, journal, NullLogger<YearInReviewService>.Instance).Get(user, 2026, 0);

            result.Basis.Should().Be("lastPlayed");
            result.JournalSince.Should().BeNull();
            result.Movies.Should().Be(0);
            result.Episodes.Should().Be(6);
            result.Series.Should().Be(1);
            result.Hours.Should().Be(5.0);
            result.TopItems.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Id = series.Object.Id.ToString("N"), Name = "Dark", Type = "Series", Count = 6, Minutes = 300 });
            result.TopGenres.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Name = "Mystery", Count = 1 });
            result.TopPeople.Should().BeNull("ein Darsteller braucht mindestens zwei Titel; die Regie zählt nicht");
            result.LongestStreakDays.Should().Be(6);
            result.FirstItem.Should().BeEquivalentTo(new { Name = "Dark", Type = "Series", Date = "2026-05-02" });
        }

        private static YearPlay Movie(string name, DateTime at, double minutes, string[]? genres = null, string[]? people = null)
        {
            var id = Guid.NewGuid();
            return new YearPlay { ItemId = id, TitleId = id, TitleName = name, At = at, Minutes = minutes, Watched = true, Genres = genres ?? Array.Empty<string>(), People = people ?? Array.Empty<string>() };
        }

        private static YearPlay Replay(YearPlay play, DateTime at, double minutes)
        {
            return new YearPlay { ItemId = play.ItemId, TitleId = play.TitleId, TitleName = play.TitleName, IsSeries = play.IsSeries, At = at, Minutes = minutes, Watched = true, Genres = play.Genres, People = play.People };
        }

        private static YearPlay Episode(Guid series, string seriesName, DateTime at, double minutes, string[]? genres = null, string[]? people = null)
        {
            return new YearPlay { ItemId = Guid.NewGuid(), TitleId = series, TitleName = seriesName, IsSeries = true, At = at, Minutes = minutes, Watched = true, Genres = genres ?? Array.Empty<string>(), People = people ?? Array.Empty<string>() };
        }
    }
}
