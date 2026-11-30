using FlatFinder.Module.Models;
using FlatFinder.Module.Services;
using FlatFinder.Module.ViewModels;
using Microsoft.Extensions.Localization;
using OrchardCore;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace FlatFinder.Module.Drivers;

// Part 31: driver of the custom widget. The widget can be placed in any zone/layer from the admin.
public sealed class LatestListingsWidgetPartDisplayDriver : ContentPartDisplayDriver<LatestListingsWidgetPart>
{
    private readonly IListingService _listingService;

    internal readonly IStringLocalizer S;

    public LatestListingsWidgetPartDisplayDriver(
        IListingService listingService,
        IStringLocalizer<LatestListingsWidgetPartDisplayDriver> stringLocalizer)
    {
        _listingService = listingService;
        S = stringLocalizer;
    }

    public override IDisplayResult Display(LatestListingsWidgetPart part, BuildPartDisplayContext context)
    {
        return Initialize<LatestListingsWidgetViewModel>(GetDisplayShapeType(context), async model =>
        {
            model.Count = part.Count;
            model.Listings = await _listingService.GetLatestListingsAsync(part.Count);
            model.TotalListings = await _listingService.CountListingsAsync();
        })
        .Location(OrchardCoreConstants.DisplayType.Detail, "Content:1");
    }

    public override IDisplayResult Edit(LatestListingsWidgetPart part, BuildPartEditorContext context)
    {
        return Initialize<LatestListingsWidgetViewModel>(GetEditorShapeType(context), model => model.Count = part.Count);
    }

    public override async Task<IDisplayResult> UpdateAsync(LatestListingsWidgetPart part, UpdatePartEditorContext context)
    {
        var model = new LatestListingsWidgetViewModel();

        await context.Updater.TryUpdateModelAsync(model, Prefix, m => m.Count);

        if (model.Count is < 1 or > 12)
        {
            context.Updater.ModelState.AddModelError(Prefix + "." + nameof(model.Count), S["Choose between 1 and 12 listings."]);
        }

        part.Count = model.Count;

        return Edit(part, context);
    }
}
