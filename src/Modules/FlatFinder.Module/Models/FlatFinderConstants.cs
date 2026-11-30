namespace FlatFinder.Module.Models;

public static class FlatFinderConstants
{
    public const string ModuleId = "FlatFinder.Module";

    public const string ListingContentType = "Listing";
    public const string LandlordContentType = "Landlord";
    public const string ReviewContentType = "Review";
    public const string ViewingRequestContentType = "ViewingRequest";

    // Part 39: every cache entry about listings depends on this signal.
    public const string ListingsCacheSignal = "FlatFinder.Listings";

    public const string DistrictsTaxonomyHandle = "alias:districts";

    // Part 27: file written into the Media Library from code.
    public const string PlaceholderImagePath = "flatfinder/no-photo.svg";
}
