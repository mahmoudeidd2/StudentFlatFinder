using FlatFinder.Module.Models;
using FlatFinder.Module.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using OrchardCore;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.Contents;
using OrchardCore.DisplayManagement.Views;
using OrchardCore.Modules;

namespace FlatFinder.Module.Drivers;

// Part 29: builds the shapes of the ListingPart for the front end (Display) and the admin editor (Edit),
// and validates what the editor posts back (UpdateAsync).
public sealed class ListingPartDisplayDriver : ContentPartDisplayDriver<ListingPart>
{
    private readonly IClock _clock;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IAuthorizationService _authorizationService;

    internal readonly IStringLocalizer S;

    public ListingPartDisplayDriver(
        IClock clock,
        IHttpContextAccessor httpContextAccessor,
        IAuthorizationService authorizationService,
        IStringLocalizer<ListingPartDisplayDriver> stringLocalizer)
    {
        _clock = clock;
        _httpContextAccessor = httpContextAccessor;
        _authorizationService = authorizationService;
        S = stringLocalizer;
    }

    public override IDisplayResult Display(ListingPart part, BuildPartDisplayContext context)
    {
        return Combine(
            // "ListingPart" in Detail view, "ListingPart_Summary" in Summary view (see Views folder).
            Initialize<ListingPartViewModel>(GetDisplayShapeType(context), async model =>
            {
                Populate(model, part);

                var user = _httpContextAccessor.HttpContext?.User;

                if (user != null)
                {
                    // Part 35: content permission check on this specific item (owner-aware).
                    model.CanEdit = await _authorizationService.AuthorizeAsync(user, CommonPermissions.EditContent, part.ContentItem);
                }
            })
            .Location(OrchardCoreConstants.DisplayType.Detail, "Content:1")
            .Location(OrchardCoreConstants.DisplayType.Summary, "Meta:5"),

            // A second shape from the same part: the "request a viewing" form, only on the detail page.
            Initialize<ListingPartViewModel>("ListingPart_ViewingRequest", model =>
            {
                Populate(model, part);
                model.CanRequestViewing = _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;
            })
            .Location(OrchardCoreConstants.DisplayType.Detail, "Content:20")
        );
    }

    public override IDisplayResult Edit(ListingPart part, BuildPartEditorContext context)
    {
        return Initialize<ListingPartViewModel>(GetEditorShapeType(context), model => Populate(model, part));
    }

    public override async Task<IDisplayResult> UpdateAsync(ListingPart part, UpdatePartEditorContext context)
    {
        var model = new ListingPartViewModel();

        await context.Updater.TryUpdateModelAsync(model, Prefix);

        // Server-side validation; errors appear next to the fields and the item is not saved.
        if (model.MonthlyRent <= 0)
        {
            context.Updater.ModelState.AddModelError(Prefix + "." + nameof(model.MonthlyRent), S["The monthly rent must be greater than 0."]);
        }

        if (model.Deposit < 0)
        {
            context.Updater.ModelState.AddModelError(Prefix + "." + nameof(model.Deposit), S["The deposit cannot be negative."]);
        }

        if (model.SizeSquareMeters is < 5 or > 500)
        {
            context.Updater.ModelState.AddModelError(Prefix + "." + nameof(model.SizeSquareMeters), S["The size must be between 5 and 500 m²."]);
        }

        if (!RoomTypes.All.Contains(model.RoomType))
        {
            context.Updater.ModelState.AddModelError(Prefix + "." + nameof(model.RoomType), S["Please choose a valid room type."]);
        }

        part.MonthlyRent = model.MonthlyRent;
        part.Deposit = model.Deposit;
        part.SizeSquareMeters = model.SizeSquareMeters;
        part.RoomType = model.RoomType;
        part.AvailableFrom = model.AvailableFrom?.Date;
        part.IsFurnished = model.IsFurnished;
        part.PetsAllowed = model.PetsAllowed;

        return Edit(part, context);
    }

    private void Populate(ListingPartViewModel model, ListingPart part)
    {
        model.MonthlyRent = part.MonthlyRent;
        model.Deposit = part.Deposit;
        model.SizeSquareMeters = part.SizeSquareMeters;
        model.RoomType = part.RoomType;
        model.AvailableFrom = part.AvailableFrom;
        model.IsFurnished = part.IsFurnished;
        model.PetsAllowed = part.PetsAllowed;
        model.ContentItem = part.ContentItem;
        model.ListingPart = part;

        if (part.AvailableFrom.HasValue)
        {
            var days = (int)Math.Ceiling((part.AvailableFrom.Value.Date - _clock.UtcNow.Date).TotalDays);
            model.DaysUntilAvailable = Math.Max(days, 0);
        }
    }
}
