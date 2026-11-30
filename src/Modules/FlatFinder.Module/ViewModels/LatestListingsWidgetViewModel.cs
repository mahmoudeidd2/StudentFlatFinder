using Microsoft.AspNetCore.Mvc.ModelBinding;
using OrchardCore.ContentManagement;

namespace FlatFinder.Module.ViewModels;

public class LatestListingsWidgetViewModel
{
    public int Count { get; set; }

    [BindNever]
    public IEnumerable<ContentItem> Listings { get; set; } = [];

    [BindNever]
    public int TotalListings { get; set; }
}
