using FlatFinder.Module.Models;
using OrchardCore.ContentManagement;
using YesSql.Indexes;

namespace FlatFinder.Module.Indexes;

// Part 32: an index table so listings can be filtered by rent, type, etc. with SQL
// instead of loading every content item and filtering in memory.
// Only the published version of a listing is indexed.
public class ListingPartIndex : MapIndex
{
    public string ContentItemId { get; set; }

    public decimal MonthlyRent { get; set; }

    public string RoomType { get; set; }

    public DateTime? AvailableFrom { get; set; }

    public bool IsFurnished { get; set; }

    public bool PetsAllowed { get; set; }

    public DateTime? PublishedUtc { get; set; }
}

public class ListingPartIndexProvider : IndexProvider<ContentItem>
{
    public override void Describe(DescribeContext<ContentItem> context)
    {
        context
            .For<ListingPartIndex>()
            .When(contentItem => contentItem.Has<ListingPart>())
            .Map(contentItem =>
            {
                // Drafts and old versions are not indexed, so the index only contains what visitors can see.
                if (!contentItem.Published || !contentItem.Latest)
                {
                    return null;
                }

                var part = contentItem.As<ListingPart>();

                if (part == null)
                {
                    return null;
                }

                return new ListingPartIndex
                {
                    ContentItemId = contentItem.ContentItemId,
                    MonthlyRent = part.MonthlyRent,
                    RoomType = part.RoomType,
                    AvailableFrom = part.AvailableFrom,
                    IsFurnished = part.IsFurnished,
                    PetsAllowed = part.PetsAllowed,
                    PublishedUtc = contentItem.PublishedUtc,
                };
            });
    }
}
