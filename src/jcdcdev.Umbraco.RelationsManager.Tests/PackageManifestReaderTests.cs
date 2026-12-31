using jcdcdev.Umbraco.Core.Web.Models.Manifests;
using jcdcdev.Umbraco.RelationsManager.Composing;

namespace jcdcdev.Umbraco.RelationsManager.Tests;

public class PackageManifestReaderTests
{
    [Fact]
    public async Task ReadPackageManifestsAsync_ReturnsBackofficeEntryPoint()
    {
        var reader = new PackageManifestReader();

        var manifests = (await reader.ReadPackageManifestsAsync()).ToList();

        var manifest = Assert.Single(manifests);
        Assert.Equal(Constants.PackageName, manifest.Name);
        Assert.False(manifest.AllowPublicAccess);
        Assert.True(manifest.AllowTelemetry);
        var entryPoint = Assert.IsType<BackofficeEntryPointManifest>(Assert.Single(manifest.Extensions));
        Assert.Equal("relations-manager.entrypoint", entryPoint.Alias);
        Assert.Equal("/App_Plugins/RelationsManager/dist/index.js", entryPoint.Js);
    }
}
