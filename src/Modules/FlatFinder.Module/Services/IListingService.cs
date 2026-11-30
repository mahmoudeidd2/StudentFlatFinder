using FlatFinder.Module.Models;
using OrchardCore.ContentManagement;

namespace FlatFinder.Module.Services;

// Part 26: our own service, registered in Startup and injected wherever it is needed.
public interface IListingService
{
    // Latest published listings (cached, see Part 39).
    Task<IEnumerable<ContentItem>> GetLatestListingsAsync(int count);

    // Number of published listings (cached).
    Task<int> CountListingsAsync();

    // Filtered listings for the /listings page, using the ListingPartIndex table (Part 32).
    Task<IEnumerable<ContentItem>> SearchAsync(ListingFilter filter, int maxResults);

    // District terms (id + name) from the "Districts" taxonomy, for the filter drop-down.
    Task<IReadOnlyList<KeyValuePair<string, string>>> GetDistrictsAsync();

    // Part 27: URL of a placeholder image stored in the Media Library (created on first use).
    Task<string> GetPlaceholderImageUrlAsync();
}
