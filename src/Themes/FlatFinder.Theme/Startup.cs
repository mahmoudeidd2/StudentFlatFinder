using Microsoft.Extensions.DependencyInjection;
using OrchardCore.Modules;
using OrchardCore.ResourceManagement;

namespace FlatFinder.Theme;

public sealed class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        // Part 24: register the theme's named stylesheets and scripts.
        services.AddResourceConfiguration<ResourceManagementOptionsConfiguration>();
    }
}
