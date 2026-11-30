using FlatFinder.Module.Models;
using OrchardCore.ContentManagement.Handlers;
using OrchardCore.Environment.Cache;
using OrchardCore.Modules;

namespace FlatFinder.Module.Handlers;

// Part 30: code that runs when a listing is created, published, unpublished or removed.
public class ListingPartHandler : ContentPartHandler<ListingPart>
{
    private readonly ISignal _signal;
    private readonly IClock _clock;

    public ListingPartHandler(ISignal signal, IClock clock)
    {
        _signal = signal;
        _clock = clock;
    }

    // Sensible defaults for a new listing in the editor.
    public override Task InitializingAsync(InitializingContentContext context, ListingPart part)
    {
        part.RoomType = RoomTypes.Room;
        part.AvailableFrom = _clock.UtcNow.Date.AddDays(14);

        return Task.CompletedTask;
    }

    // Part 39: whenever the set of visible listings changes, every cached list becomes invalid.
    public override Task PublishedAsync(PublishContentContext context, ListingPart part)
        => _signal.SignalTokenAsync(FlatFinderConstants.ListingsCacheSignal);

    public override Task UnpublishedAsync(PublishContentContext context, ListingPart part)
        => _signal.SignalTokenAsync(FlatFinderConstants.ListingsCacheSignal);

    public override Task RemovedAsync(RemoveContentContext context, ListingPart part)
        => _signal.SignalTokenAsync(FlatFinderConstants.ListingsCacheSignal);
}
