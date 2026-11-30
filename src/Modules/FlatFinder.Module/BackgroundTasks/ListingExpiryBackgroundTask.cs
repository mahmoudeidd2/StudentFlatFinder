using FlatFinder.Module.Indexes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrchardCore.BackgroundTasks;
using OrchardCore.ContentManagement;
using OrchardCore.Modules;
using YesSql;

namespace FlatFinder.Module.BackgroundTasks;

// Part 38: runs every night at 03:00 and unpublishes listings whose "available from" date
// is more than 60 days in the past (the flat is most likely rented by then).
// It can be switched on/off and rescheduled in the admin: Configuration > Tasks.
[BackgroundTask(
    Title = "Flat Finder: expire old listings",
    Schedule = "0 3 * * *",
    Description = "Unpublishes listings that became available more than 60 days ago.")]
public sealed class ListingExpiryBackgroundTask : IBackgroundTask
{
    public const int ExpiryDays = 60;

    private readonly IClock _clock;
    private readonly ILogger _logger;

    public ListingExpiryBackgroundTask(IClock clock, ILogger<ListingExpiryBackgroundTask> logger)
    {
        _clock = clock;
        _logger = logger;
    }

    public async Task DoWorkAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        // Background tasks are singletons, so scoped services come from the provided scope.
        var session = serviceProvider.GetRequiredService<ISession>();
        var contentManager = serviceProvider.GetRequiredService<IContentManager>();

        var limit = _clock.UtcNow.Date.AddDays(-ExpiryDays);

        var expired = await session
            .QueryIndex<ListingPartIndex>(index => index.AvailableFrom < limit)
            .ListAsync(cancellationToken);

        foreach (var row in expired)
        {
            var listing = await contentManager.GetAsync(row.ContentItemId, VersionOptions.Published);

            if (listing != null)
            {
                await contentManager.UnpublishAsync(listing);
                _logger.LogInformation("Listing '{Listing}' expired and was unpublished.", listing.DisplayText);
            }
        }
    }
}
