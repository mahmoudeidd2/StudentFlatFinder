namespace FlatFinder.Module.Models;

// The filters shown on the /listings page.
public class ListingFilter
{
    public decimal? MaxRent { get; set; }

    public string RoomType { get; set; }

    public bool FurnishedOnly { get; set; }

    public bool PetsAllowed { get; set; }

    public string DistrictId { get; set; }
}
