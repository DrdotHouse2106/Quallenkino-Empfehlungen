using FluentAssertions;
using Jellyfin.Plugin.LocalRecs.Avatars;
using Jellyfin.Plugin.LocalRecs.Worlds;
using Xunit;

namespace Jellyfin.Plugin.LocalRecs.Tests.Unit
{
    /// <summary>
    /// Tests für die Standard-Adressen: frühere Adressen gehen auf die aktuelle, eigene bleiben.
    /// </summary>
    public class DefaultSourceTests
    {
        [Theory]
        [InlineData(WorldListSource.DefaultUrl, WorldListSource.DefaultUrl)]
        [InlineData(WorldListSource.RenamedDefaultUrl, WorldListSource.DefaultUrl)]
        [InlineData(" " + WorldListSource.FormerDefaultUrl + " ", WorldListSource.DefaultUrl)]
        [InlineData("https://welten.example/welten.json", "https://welten.example/welten.json")]
        [InlineData("/config/welten.json", "/config/welten.json")]
        [InlineData("", "")]
        [InlineData(null, null)]
        public void WorldList(string? configured, string? expected)
        {
            WorldListSource.Normalize(configured).Should().Be(expected);
        }

        [Theory]
        [InlineData(null, AvatarService.DefaultCatalogUrl)]
        [InlineData("", AvatarService.DefaultCatalogUrl)]
        [InlineData(AvatarService.RenamedDefaultCatalogUrl, AvatarService.DefaultCatalogUrl)]
        [InlineData("https://icons.example/icons.json", "https://icons.example/icons.json")]
        public void AvatarCatalog(string? configured, string expected)
        {
            AvatarService.NormalizeCatalog(configured).Should().Be(expected);
        }
    }
}
