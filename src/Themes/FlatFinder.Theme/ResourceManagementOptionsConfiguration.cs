using Microsoft.Extensions.Options;
using OrchardCore.ResourceManagement;

namespace FlatFinder.Theme;

// Part 24: the resource manifest. Templates ask for resources by NAME
// ({% style name: "flatfinder" %}) and the resource manager adds each file once,
// together with its dependencies, in the right place of the page.
public sealed class ResourceManagementOptionsConfiguration : IConfigureOptions<ResourceManagementOptions>
{
    private static readonly ResourceManifest _manifest;

    static ResourceManagementOptionsConfiguration()
    {
        _manifest = new ResourceManifest();

        _manifest
            .DefineStyle("flatfinder")
            .SetUrl("~/FlatFinder.Theme/css/flatfinder.min.css", "~/FlatFinder.Theme/css/flatfinder.css")
            .SetDependencies("bootstrap:5")
            .SetVersion("1.0.0");

        _manifest
            .DefineScript("flatfinder-gallery")
            .SetUrl("~/FlatFinder.Theme/js/gallery.min.js", "~/FlatFinder.Theme/js/gallery.js")
            .SetVersion("1.0.0");
    }

    public void Configure(ResourceManagementOptions options)
    {
        options.ResourceManifests.Add(_manifest);
    }
}
