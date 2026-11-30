using System.Globalization;
using FlatFinder.Module.Models;
using OrchardCore.ContentFields.Fields;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Handlers;

namespace FlatFinder.Module.Handlers;

// Part 30: a general content handler. Reviews and viewing requests have no title field,
// so their display text (used in the admin lists) is built from their fields.
public class ReviewDisplayTextHandler : ContentHandlerBase
{
    public override Task UpdatedAsync(UpdateContentContext context)
    {
        SetDisplayText(context.ContentItem);

        return Task.CompletedTask;
    }

    public override Task CreatingAsync(CreateContentContext context)
    {
        SetDisplayText(context.ContentItem);

        return Task.CompletedTask;
    }

    private static void SetDisplayText(ContentItem contentItem)
    {
        if (contentItem.ContentType == FlatFinderConstants.ReviewContentType)
        {
            var part = contentItem.Get<ContentPart>(FlatFinderConstants.ReviewContentType);
            var reviewer = part?.Get<TextField>("ReviewerName")?.Text;
            var rating = part?.Get<NumericField>("Rating")?.Value;

            if (!string.IsNullOrWhiteSpace(reviewer))
            {
                contentItem.DisplayText = rating.HasValue
                    ? $"{reviewer} ({rating.Value.ToString("0", CultureInfo.InvariantCulture)}/5)"
                    : reviewer;
            }
        }
        else if (contentItem.ContentType == FlatFinderConstants.ViewingRequestContentType)
        {
            var part = contentItem.Get<ContentPart>(FlatFinderConstants.ViewingRequestContentType);
            var name = part?.Get<TextField>("VisitorName")?.Text;

            if (!string.IsNullOrWhiteSpace(name))
            {
                contentItem.DisplayText = $"Viewing request from {name}";
            }
        }
    }
}
