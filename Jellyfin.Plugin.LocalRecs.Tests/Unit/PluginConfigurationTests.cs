using System;
using FluentAssertions;
using Jellyfin.Plugin.LocalRecs.Configuration;
using Jellyfin.Plugin.LocalRecs.Utilities;
using Xunit;

namespace Jellyfin.Plugin.LocalRecs.Tests.Unit
{
    /// <summary>
    /// Tests: unzulässige Werte der Einstellungen werden beim Laden und Speichern auf sichere begrenzt.
    /// </summary>
    public class PluginConfigurationTests
    {
        [Fact]
        public void Defaults_AreValid_AndStayUnchanged()
        {
            var config = new PluginConfiguration();

            config.Validate().Should().BeEmpty();
            config.Normalize().Should().BeEmpty();
            config.RecencyDecayHalfLifeDays.Should().Be(365.0);
            config.MovieRecommendationCount.Should().Be(25);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-30.0)]
        [InlineData(double.NaN)]
        public void HalfLifeNotPositive_BecomesDefault_AndDecayDoesNotThrow(double halfLife)
        {
            var config = new PluginConfiguration { RecencyDecayHalfLifeDays = halfLife };

            config.Normalize().Should().ContainSingle(e => e.Contains("RecencyDecayHalfLifeDays", StringComparison.Ordinal));

            config.RecencyDecayHalfLifeDays.Should().Be(365.0);
            var weight = () => WeightCalculator.ComputeCombinedWeight(10, config.RecencyDecayHalfLifeDays, true, (float)config.FavoriteBoost, (float)config.RecentWatchBoost);
            weight.Should().NotThrow();
            config.Validate().Should().BeEmpty();
        }

        [Fact]
        public void InvalidValues_AreLimitedToSafeOnes()
        {
            var config = new PluginConfiguration
            {
                MovieRecommendationCount = -5,
                TvRecommendationCount = -1,
                FavoriteBoost = -2,
                RecentWatchBoost = double.NaN,
                MinWatchedItemsForPersonalization = -3,
                MaxVocabularyActors = -1,
                MaxVocabularyDirectors = -1,
                MaxVocabularyTags = -1,
                RatingProximityWeight = 7,
                MinCommunityRating = 55,
                RatingQualityWeight = -0.5
            };

            config.Normalize().Should().HaveCount(11);

            config.MovieRecommendationCount.Should().Be(0);
            config.TvRecommendationCount.Should().Be(0);
            config.FavoriteBoost.Should().Be(0);
            config.RecentWatchBoost.Should().Be(1.0, "keine Zahl → Standardwert");
            config.MinWatchedItemsForPersonalization.Should().Be(0);
            config.MaxVocabularyActors.Should().Be(0);
            config.MaxVocabularyDirectors.Should().Be(0);
            config.MaxVocabularyTags.Should().Be(0);
            config.RatingProximityWeight.Should().Be(1);
            config.MinCommunityRating.Should().Be(10);
            config.RatingQualityWeight.Should().Be(0);
            config.Validate().Should().BeEmpty();
        }

        [Fact]
        public void ValidValues_AreNotTouched()
        {
            var config = new PluginConfiguration { RecencyDecayHalfLifeDays = 0.001, FavoriteBoost = 12, MovieRecommendationCount = 0, MinCommunityRating = 0 };

            config.Normalize().Should().BeEmpty();

            config.RecencyDecayHalfLifeDays.Should().Be(0.001);
            config.FavoriteBoost.Should().Be(12);
            config.MovieRecommendationCount.Should().Be(0);
            config.MinCommunityRating.Should().Be(0);
        }
    }
}
