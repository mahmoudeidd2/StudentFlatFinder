using FlatFinder.Module.BackgroundTasks;
using FlatFinder.Module.Drivers;
using FlatFinder.Module.Events;
using FlatFinder.Module.Filters;
using FlatFinder.Module.Handlers;
using FlatFinder.Module.Indexes;
using FlatFinder.Module.Models;
using FlatFinder.Module.Navigation;
using FlatFinder.Module.Permissions;
using FlatFinder.Module.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using OrchardCore.BackgroundTasks;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Handlers;
using OrchardCore.Data;
using OrchardCore.Data.Migration;
using OrchardCore.Modules;
using OrchardCore.Navigation;
using OrchardCore.Security.Permissions;
using OrchardCore.Users.Events;

namespace FlatFinder.Module;

// Part 26: everything the module provides is registered here through dependency injection.
public sealed class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        // Part 26: our own service.
        services.AddScoped<IListingService, ListingService>();

        // Part 28 + 29 + 30: content part, its display driver and its handler.
        services.AddContentPart<ListingPart>()
            .UseDisplayDriver<ListingPartDisplayDriver>()
            .AddHandler<ListingPartHandler>();

        // Part 31: the widget's part.
        services.AddContentPart<LatestListingsWidgetPart>()
            .UseDisplayDriver<LatestListingsWidgetPartDisplayDriver>();

        // Part 30: handler for all content items (reviews / viewing requests display text).
        services.AddScoped<IContentHandler, ReviewDisplayTextHandler>();

        // Part 28 + 32: migrations (content definitions and index table) and the index provider.
        services.AddDataMigration<Migrations>();
        services.AddIndexProvider<ListingPartIndexProvider>();

        // Part 33: filter that injects a shape into the layout.
        services.Configure<MvcOptions>(options => options.Filters.Add<ScamWarningFilter>());

        // Part 34: event handler for logins.
        services.AddScoped<ILoginFormEvent, LoginGreeting>();

        // Part 35 + 36: custom permissions.
        services.AddPermissionProvider<FlatFinderPermissions>();

        // Part 37: admin menu item.
        services.AddNavigationProvider<AdminMenu>();

        // Part 38: background task (singleton).
        services.AddSingleton<IBackgroundTask, ListingExpiryBackgroundTask>();
    }

    public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IServiceProvider serviceProvider)
    {
        routes.MapAreaControllerRoute(
            name: "FlatFinder.Listings",
            areaName: FlatFinderConstants.ModuleId,
            pattern: "listings",
            defaults: new { controller = "Listings", action = "Index" });

        routes.MapAreaControllerRoute(
            name: "FlatFinder.RequestViewing",
            areaName: FlatFinderConstants.ModuleId,
            pattern: "listings/{contentItemId}/request-viewing",
            defaults: new { controller = "Listings", action = "RequestViewing" });

        routes.MapAreaControllerRoute(
            name: "FlatFinder.SubmitReview",
            areaName: FlatFinderConstants.ModuleId,
            pattern: "landlords/{contentItemId}/review",
            defaults: new { controller = "Listings", action = "SubmitReview" });
    }
}
