using OrchardCore.ContentManagement;

namespace FlatFinder.Module.ViewModels;

public class ModerationViewModel
{
    public IReadOnlyList<PendingReview> PendingReviews { get; set; } = [];
}

public class PendingReview
{
    public ContentItem Review { get; set; }

    public string ReviewerName { get; set; }

    public decimal? Rating { get; set; }

    public string Comment { get; set; }

    public string LandlordId { get; set; }

    public ContentItem Landlord { get; set; }
}
