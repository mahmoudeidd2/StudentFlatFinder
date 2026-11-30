using FlatFinder.Module.Models;
using FlatFinder.Module.Permissions;
using FlatFinder.Module.Services;
using FlatFinder.Module.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display;
using OrchardCore.DisplayManagement;
using OrchardCore.DisplayManagement.ModelBinding;
using OrchardCore.DisplayManagement.Notify;

namespace FlatFinder.Module.Controllers;

// Front-end pages of the module: /listings (search with filters) and the forms
// posted from listing and landlord pages.
public sealed class ListingsController : Controller
{
    private readonly IListingService _listingService;
    private readonly IContentManager _contentManager;
    private readonly IContentItemDisplayManager _contentItemDisplayManager;
    private readonly IUpdateModelAccessor _updateModelAccessor;
    private readonly IAuthorizationService _authorizationService;
    private readonly INotifier _notifier;

    internal readonly IHtmlLocalizer H;

    public ListingsController(
        IListingService listingService,
        IContentManager contentManager,
        IContentItemDisplayManager contentItemDisplayManager,
        IUpdateModelAccessor updateModelAccessor,
        IAuthorizationService authorizationService,
        INotifier notifier,
        IHtmlLocalizer<ListingsController> htmlLocalizer)
    {
        _listingService = listingService;
        _contentManager = contentManager;
        _contentItemDisplayManager = contentItemDisplayManager;
        _updateModelAccessor = updateModelAccessor;
        _authorizationService = authorizationService;
        _notifier = notifier;
        H = htmlLocalizer;
    }

    // GET /listings?MaxRent=150000&RoomType=Studio&FurnishedOnly=true&DistrictId=...
    public async Task<IActionResult> Index(ListingFilter filter)
    {
        var listings = await _listingService.SearchAsync(filter, maxResults: 50);

        // Every listing is rendered with its "Summary" display type, so the theme's
        // Content-Listing.Summary template and placement rules apply.
        var shapes = new List<IShape>();

        foreach (var listing in listings)
        {
            shapes.Add(await _contentItemDisplayManager.BuildDisplayAsync(listing, _updateModelAccessor.ModelUpdater, OrchardCoreConstants.DisplayType.Summary));
        }

        return View(new ListingsIndexViewModel
        {
            Filter = filter,
            Listings = shapes,
            Districts = await _listingService.GetDistrictsAsync(),
        });
    }

    // POST /listings/{contentItemId}/request-viewing
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestViewing(string contentItemId, ViewingRequestInput input, string returnUrl)
    {
        var listing = await _contentManager.GetAsync(contentItemId, VersionOptions.Published);

        if (listing == null || listing.ContentType != FlatFinderConstants.ListingContentType)
        {
            return NotFound();
        }

        // Part 35: permission check in code.
        if (!await _authorizationService.AuthorizeAsync(User, FlatFinderPermissions.RequestViewings))
        {
            return Forbid();
        }

        var listingUrl = SafeReturnUrl(returnUrl);

        if (!ModelState.IsValid)
        {
            await _notifier.ErrorAsync(H["Please enter your name and a valid email address."]);
            return LocalRedirect(listingUrl);
        }

        var request = await _contentManager.NewAsync(FlatFinderConstants.ViewingRequestContentType);

        // Fills the fields defined in the recipe (ViewingRequest part).
        request.Merge(new
        {
            ViewingRequest = new
            {
                Listing = new { ContentItemIds = new[] { contentItemId } },
                VisitorName = new { Text = input.Name },
                VisitorEmail = new { Text = input.Email },
                PreferredDate = new { Value = input.PreferredDate },
                Message = new { Text = input.Message ?? string.Empty },
            },
        });

        request.Owner = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        request.Author = User.Identity?.Name;

        // The "Viewing request received" workflow listens to this event and shows the confirmation message.
        await _contentManager.CreateAsync(request, VersionOptions.Published);

        return LocalRedirect(listingUrl);
    }

    // POST /landlords/{contentItemId}/review
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitReview(string contentItemId, ReviewInput input, string returnUrl)
    {
        var landlord = await _contentManager.GetAsync(contentItemId, VersionOptions.Published);

        if (landlord == null || landlord.ContentType != FlatFinderConstants.LandlordContentType)
        {
            return NotFound();
        }

        if (!await _authorizationService.AuthorizeAsync(User, FlatFinderPermissions.SubmitReviews))
        {
            return Forbid();
        }

        var landlordUrl = SafeReturnUrl(returnUrl);

        if (!ModelState.IsValid)
        {
            await _notifier.ErrorAsync(H["Please choose a rating from 1 to 5 and write at least 10 characters."]);
            return LocalRedirect(landlordUrl);
        }

        var review = await _contentManager.NewAsync(FlatFinderConstants.ReviewContentType);

        review.Merge(new
        {
            Review = new
            {
                Landlord = new { ContentItemIds = new[] { contentItemId } },
                ReviewerName = new { Text = User.Identity?.Name },
                Rating = new { Value = input.Rating },
                Comment = new { Text = input.Comment },
            },
        });

        review.Owner = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        review.Author = User.Identity?.Name;

        // Saved as a DRAFT: it only becomes visible after a moderator approves it.
        await _contentManager.CreateAsync(review, VersionOptions.Draft);

        return LocalRedirect(landlordUrl);
    }

    // Only redirect back to pages of this site (protects against open redirects).
    private string SafeReturnUrl(string returnUrl)
        => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "~/";
}
