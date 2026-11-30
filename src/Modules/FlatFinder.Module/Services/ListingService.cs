using System.Text;
using FlatFinder.Module.Indexes;
using FlatFinder.Module.Models;
using Microsoft.Extensions.Caching.Memory;
using OrchardCore.ContentManagement;
using OrchardCore.Environment.Cache;
using OrchardCore.Media;
using OrchardCore.Taxonomies.Indexing;
using OrchardCore.Taxonomies.Models;
using YesSql;

namespace FlatFinder.Module.Services;

public class ListingService : IListingService
{
    private const string LatestCacheKey = "FlatFinder.LatestListingIds";
    private const string CountCacheKey = "FlatFinder.ListingCount";
    private const string PlaceholderCacheKey = "FlatFinder.PlaceholderImage";

    private readonly ISession _session;
    private readonly IContentManager _contentManager;
    private readonly IContentHandleManager _contentHandleManager;
    private readonly IMemoryCache _memoryCache;
    private readonly ISignal _signal;
    private readonly IMediaFileStore _mediaFileStore;

    public ListingService(
        ISession session,
        IContentManager contentManager,
        IContentHandleManager contentHandleManager,
        IMemoryCache memoryCache,
        ISignal signal,
        IMediaFileStore mediaFileStore)
    {
        _session = session;
        _contentManager = contentManager;
        _contentHandleManager = contentHandleManager;
        _memoryCache = memoryCache;
        _signal = signal;
        _mediaFileStore = mediaFileStore;
    }

    public async Task<IEnumerable<ContentItem>> GetLatestListingsAsync(int count)
    {
        count = Math.Clamp(count, 1, 12);
        var cacheKey = $"{LatestCacheKey}.{count}";

        // Part 39: only the IDs are cached. The entry is dropped when the signal fires (see ListingPartHandler).
        if (!_memoryCache.TryGetValue(cacheKey, out string[] ids))
        {
            var rows = await _session
                .QueryIndex<ListingPartIndex>()
                .OrderByDescending(index => index.PublishedUtc)
                .Take(count)
                .ListAsync();

            ids = rows.Select(row => row.ContentItemId).ToArray();

            _memoryCache.Set(cacheKey, ids, new MemoryCacheEntryOptions()
                .AddExpirationToken(_signal.GetToken(FlatFinderConstants.ListingsCacheSignal))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)));
        }

        return await LoadInOrderAsync(ids);
    }

    public async Task<int> CountListingsAsync()
    {
        if (!_memoryCache.TryGetValue(CountCacheKey, out int count))
        {
            count = await _session.QueryIndex<ListingPartIndex>().CountAsync();

            _memoryCache.Set(CountCacheKey, count, new MemoryCacheEntryOptions()
                .AddExpirationToken(_signal.GetToken(FlatFinderConstants.ListingsCacheSignal)));
        }

        return count;
    }

    public async Task<IEnumerable<ContentItem>> SearchAsync(ListingFilter filter, int maxResults)
    {
        // Part 32: query the content items through our own index table.
        var query = _session.Query<ContentItem, ListingPartIndex>();

        if (filter.MaxRent.HasValue)
        {
            var maxRent = filter.MaxRent.Value;
            query = query.Where(index => index.MonthlyRent <= maxRent);
        }

        if (!string.IsNullOrEmpty(filter.RoomType))
        {
            var roomType = filter.RoomType;
            query = query.Where(index => index.RoomType == roomType);
        }

        if (filter.FurnishedOnly)
        {
            query = query.Where(index => index.IsFurnished == true);
        }

        if (filter.PetsAllowed)
        {
            query = query.Where(index => index.PetsAllowed == true);
        }

        var ordered = query.OrderBy(index => index.MonthlyRent);
        IQuery<ContentItem> finalQuery = ordered;

        // Combine with the built-in taxonomy index (a second index table) to filter by district.
        if (!string.IsNullOrEmpty(filter.DistrictId))
        {
            var districtId = filter.DistrictId;
            finalQuery = ordered.With<TaxonomyIndex>(index => index.TermContentItemId == districtId && index.Published == true);
        }

        return await finalQuery.Take(maxResults).ListAsync();
    }

    public async Task<IReadOnlyList<KeyValuePair<string, string>>> GetDistrictsAsync()
    {
        var taxonomyId = await _contentHandleManager.GetContentItemIdAsync(FlatFinderConstants.DistrictsTaxonomyHandle);

        if (string.IsNullOrEmpty(taxonomyId))
        {
            return [];
        }

        var taxonomy = await _contentManager.GetAsync(taxonomyId);
        var terms = taxonomy?.As<TaxonomyPart>()?.Terms;

        if (terms == null)
        {
            return [];
        }

        return terms
            .Select(term => new KeyValuePair<string, string>(term.ContentItemId, term.DisplayText))
            .ToList();
    }

    public async Task<string> GetPlaceholderImageUrlAsync()
    {
        // Part 27: check the Media Library and write the file from code if it is missing.
        // The check itself is remembered for an hour so it does not hit the file system on every request.
        if (!_memoryCache.TryGetValue(PlaceholderCacheKey, out bool exists) || !exists)
        {
            var fileInfo = await _mediaFileStore.GetFileInfoAsync(FlatFinderConstants.PlaceholderImagePath);

            if (fileInfo == null)
            {
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(PlaceholderSvg));
                await _mediaFileStore.CreateFileFromStreamAsync(FlatFinderConstants.PlaceholderImagePath, stream, overwrite: true);
            }

            _memoryCache.Set(PlaceholderCacheKey, true, TimeSpan.FromHours(1));
        }

        return _mediaFileStore.MapPathToPublicUrl(FlatFinderConstants.PlaceholderImagePath);
    }

    // Part 40: load all items in one database call, then restore the original order.
    private async Task<IEnumerable<ContentItem>> LoadInOrderAsync(string[] ids)
    {
        if (ids.Length == 0)
        {
            return [];
        }

        var items = await _contentManager.GetAsync(ids, VersionOptions.Published);
        var byId = items.ToDictionary(item => item.ContentItemId);

        return ids.Where(byId.ContainsKey).Select(id => byId[id]).ToList();
    }

    private const string PlaceholderSvg =
        """
        <svg xmlns="http://www.w3.org/2000/svg" width="800" height="533" viewBox="0 0 800 533">
          <rect width="800" height="533" fill="#e9eef3"/>
          <path d="M250 330 L400 210 L550 330 Z" fill="#9fb3c8"/>
          <rect x="300" y="330" width="200" height="110" fill="#9fb3c8"/>
          <rect x="375" y="370" width="50" height="70" fill="#e9eef3"/>
          <text x="400" y="490" font-family="Arial, sans-serif" font-size="28" fill="#5b7083" text-anchor="middle">No photo yet</text>
        </svg>
        """;
}
