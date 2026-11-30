using OrchardCore.ContentManagement;

namespace FlatFinder.Module.Models;

// Part 31: the part used by the custom "LatestListingsWidget" widget type.
public class LatestListingsWidgetPart : ContentPart
{
    public int Count { get; set; } = 3;
}
