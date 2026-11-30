using FlatFinder.Module.Models;
using FlatFinder.Module.Permissions;
using FlatFinder.Module.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.Admin;
using OrchardCore.ContentFields.Fields;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Records;
using OrchardCore.DisplayManagement.Notify;
using YesSql;

namespace FlatFinder.Module.Controllers;

// Part 36/37: an admin page, protected by our own permission and linked from the admin menu.
// Lists reviews that are still drafts and lets a moderator publish (approve) or delete (reject) them.
public sealed class ModerationController : Controller
{
    private readonly ISession _session;
    private readonly IContentManager _contentManager;
    private readonly IAuthorizationService _authorizationService;
    private readonly INotifier _notifier;

    internal readonly IHtmlLocalizer H;

    public ModerationController(
        ISession session,
        IContentManager contentManager,
        IAuthorizationService authorizationService,
        INotifier notifier,
        IHtmlLocalizer<ModerationController> htmlLocalizer)
    {
        _session = session;
        _contentManager = contentManager;
        _authorizationService = authorizationService;
        _notifier = notifier;
        H = htmlLocalizer;
    }

    [Admin("FlatFinder/Moderation", "FlatFinderModeration")]
    public async Task<IActionResult> Index()
    {
        if (!await _authorizationService.AuthorizeAsync(User, FlatFinderPermissions.ModerateReviews))
        {
            return Forbid();
        }

        // Latest version is a draft = waiting for approval.
        var drafts = await _session
            .Query<ContentItem, ContentItemIndex>(index =>
                index.ContentType == FlatFinderConstants.ReviewContentType &&
                index.Latest == true &&
                index.Published == false)
            .OrderBy(index => index.CreatedUtc)
            .ListAsync();

        var landlordIds = new HashSet<string>();
        var pending = new List<PendingReview>();

        foreach (var review in drafts)
        {
            var part = review.Get<ContentPart>(FlatFinderConstants.ReviewContentType);
            var landlordId = part?.Get<ContentPickerField>("Landlord")?.ContentItemIds?.FirstOrDefault();

            if (landlordId != null)
            {
                landlordIds.Add(landlordId);
            }

            pending.Add(new PendingReview
            {
                Review = review,
                ReviewerName = part?.Get<TextField>("ReviewerName")?.Text,
                Rating = part?.Get<NumericField>("Rating")?.Value,
                Comment = part?.Get<TextField>("Comment")?.Text,
                LandlordId = landlordId,
            });
        }

        // Part 40: load all landlords with one query instead of one query per review.
        var landlords = (await _contentManager.GetAsync(landlordIds, VersionOptions.Published))
            .ToDictionary(item => item.ContentItemId);

        foreach (var item in pending)
        {
            if (item.LandlordId != null && landlords.TryGetValue(item.LandlordId, out var landlord))
            {
                item.Landlord = landlord;
            }
        }

        return View(new ModerationViewModel { PendingReviews = pending });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Admin("FlatFinder/Moderation/Approve/{id}", "FlatFinderModerationApprove")]
    public async Task<IActionResult> Approve(string id)
    {
        if (!await _authorizationService.AuthorizeAsync(User, FlatFinderPermissions.ModerateReviews))
        {
            return Forbid();
        }

        var review = await _contentManager.GetAsync(id, VersionOptions.Latest);

        if (review == null || review.ContentType != FlatFinderConstants.ReviewContentType)
        {
            return NotFound();
        }

        await _contentManager.PublishAsync(review);
        await _notifier.SuccessAsync(H["The review \"{0}\" is now visible on the landlord's page.", review.DisplayText]);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Admin("FlatFinder/Moderation/Reject/{id}", "FlatFinderModerationReject")]
    public async Task<IActionResult> Reject(string id)
    {
        if (!await _authorizationService.AuthorizeAsync(User, FlatFinderPermissions.ModerateReviews))
        {
            return Forbid();
        }

        var review = await _contentManager.GetAsync(id, VersionOptions.Latest);

        if (review == null || review.ContentType != FlatFinderConstants.ReviewContentType)
        {
            return NotFound();
        }

        await _contentManager.RemoveAsync(review);
        await _notifier.WarningAsync(H["The review \"{0}\" was rejected and deleted.", review.DisplayText]);

        return RedirectToAction(nameof(Index));
    }
}
