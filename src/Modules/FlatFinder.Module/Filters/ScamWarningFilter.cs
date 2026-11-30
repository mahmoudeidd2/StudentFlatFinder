using FlatFinder.Module.Models;
using FlatFinder.Module.Services;
using Microsoft.AspNetCore.Mvc.Filters;
using OrchardCore.Admin;
using OrchardCore.DisplayManagement;
using OrchardCore.DisplayManagement.Layout;

namespace FlatFinder.Module.Filters;

// Part 33: an MVC result filter that injects a shape into the layout of every front-end page,
// without touching any template. The theme renders the "Banner" zone.
public sealed class ScamWarningFilter : IAsyncResultFilter
{
    private readonly ILayoutAccessor _layoutAccessor;
    private readonly IShapeFactory _shapeFactory;
    private readonly IListingService _listingService;

    public ScamWarningFilter(ILayoutAccessor layoutAccessor, IShapeFactory shapeFactory, IListingService listingService)
    {
        _layoutAccessor = layoutAccessor;
        _shapeFactory = shapeFactory;
        _listingService = listingService;
    }

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        // Only full pages of the public site, not the admin, API calls or redirects.
        if (!context.IsViewOrPageResult() || AdminAttribute.IsApplied(context.HttpContext))
        {
            await next();
            return;
        }

        var listingCount = await _listingService.CountListingsAsync();

        // Makes sure the "no photo" image used by the theme exists in the Media Library (Part 27).
        await _listingService.GetPlaceholderImageUrlAsync();

        var layout = await _layoutAccessor.GetLayoutAsync();

        if (layout.Zones["Banner"] is IShape zone)
        {
            var banner = await _shapeFactory.CreateAsync<ScamWarningBanner>("ScamWarningBanner", model => model.ListingCount = listingCount);
            await zone.AddAsync(banner, "0");
        }

        await next();
    }
}

public class ScamWarningBanner
{
    public int ListingCount { get; set; }
}
