using FlatFinder.Module.Models;
using OrchardCore.DisplayManagement;

namespace FlatFinder.Module.ViewModels;

public class ListingsIndexViewModel
{
    public ListingFilter Filter { get; set; } = new();

    public IReadOnlyList<IShape> Listings { get; set; } = [];

    public IReadOnlyList<KeyValuePair<string, string>> Districts { get; set; } = [];

    public IReadOnlyList<string> RoomTypes { get; set; } = Models.RoomTypes.All;
}
