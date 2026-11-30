using FlatFinder.Module.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using OrchardCore.ContentManagement;

namespace FlatFinder.Module.ViewModels;

// Part 29: what the display and editor templates of the ListingPart work with.
public class ListingPartViewModel
{
    public decimal MonthlyRent { get; set; }

    public decimal Deposit { get; set; }

    public int SizeSquareMeters { get; set; }

    public string RoomType { get; set; }

    public DateTime? AvailableFrom { get; set; }

    public bool IsFurnished { get; set; }

    public bool PetsAllowed { get; set; }

    // Display-only values computed by the driver.
    [BindNever]
    public int? DaysUntilAvailable { get; set; }

    [BindNever]
    public bool CanEdit { get; set; }

    [BindNever]
    public bool CanRequestViewing { get; set; }

    [BindNever]
    public ContentItem ContentItem { get; set; }

    [BindNever]
    public ListingPart ListingPart { get; set; }

    [BindNever]
    public IReadOnlyList<string> RoomTypes { get; set; } = Models.RoomTypes.All;
}
