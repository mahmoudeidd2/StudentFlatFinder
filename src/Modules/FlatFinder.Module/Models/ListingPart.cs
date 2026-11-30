using OrchardCore.ContentManagement;

namespace FlatFinder.Module.Models;

// Part 28: a content part defined in C#. Its data is stored inside the content item's JSON,
// e.g. { "ListingPart": { "MonthlyRent": 180000, ... } }.
public class ListingPart : ContentPart
{
    public decimal MonthlyRent { get; set; }

    public decimal Deposit { get; set; }

    public int SizeSquareMeters { get; set; }

    // "Room", "Studio" or "Apartment"
    public string RoomType { get; set; }

    public DateTime? AvailableFrom { get; set; }

    public bool IsFurnished { get; set; }

    public bool PetsAllowed { get; set; }
}
