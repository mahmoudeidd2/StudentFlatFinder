using FlatFinder.Module.Indexes;
using FlatFinder.Module.Models;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.ContentManagement.Metadata.Settings;
using OrchardCore.Data.Migration;
using YesSql.Sql;

namespace FlatFinder.Module;

// Part 28 + 31 + 32: content definitions and the index table created from code.
// The recipe later adds the fields (photos, landlord, district...) to the same "Listing" type.
public sealed class Migrations : DataMigration
{
    private readonly IContentDefinitionManager _contentDefinitionManager;

    public Migrations(IContentDefinitionManager contentDefinitionManager)
    {
        _contentDefinitionManager = contentDefinitionManager;
    }

    public async Task<int> CreateAsync()
    {
        await _contentDefinitionManager.AlterPartDefinitionAsync(nameof(ListingPart), part => part
            .Attachable()
            .WithDisplayName("Listing details")
            .WithDescription("Rent, deposit, size and availability of a flat or room."));

        await _contentDefinitionManager.AlterTypeDefinitionAsync(FlatFinderConstants.ListingContentType, type => type
            .WithDisplayName("Listing")
            .Creatable()
            .Listable()
            .Draftable()
            .Versionable()
            .Securable()
            .WithPart("TitlePart", part => part.WithPosition("0"))
            .WithPart(nameof(ListingPart), part => part.WithPosition("2"))
            .WithPart("HtmlBodyPart", part => part
                .WithPosition("4")
                .WithDisplayName("Description")));

        await SchemaBuilder.CreateMapIndexTableAsync<ListingPartIndex>(table => table
            .Column<string>(nameof(ListingPartIndex.ContentItemId), column => column.WithLength(26))
            .Column<decimal>(nameof(ListingPartIndex.MonthlyRent))
            .Column<string>(nameof(ListingPartIndex.RoomType), column => column.WithLength(20))
            .Column<DateTime>(nameof(ListingPartIndex.AvailableFrom), column => column.Nullable())
            .Column<bool>(nameof(ListingPartIndex.IsFurnished))
            .Column<bool>(nameof(ListingPartIndex.PetsAllowed))
            .Column<DateTime>(nameof(ListingPartIndex.PublishedUtc), column => column.Nullable())
        );

        await SchemaBuilder.AlterIndexTableAsync<ListingPartIndex>(table => table
            .CreateIndex("IDX_ListingPartIndex_DocumentId",
                "DocumentId",
                nameof(ListingPartIndex.ContentItemId),
                nameof(ListingPartIndex.MonthlyRent),
                nameof(ListingPartIndex.RoomType))
        );

        // Shortcut: a fresh install runs the update steps too, then reports the final version.
        await UpdateFrom1Async();

        return 2;
    }

    // Part 28: migrations are versioned. Sites created with version 1 get the widget through this step.
    public async Task<int> UpdateFrom1Async()
    {
        await _contentDefinitionManager.AlterPartDefinitionAsync(nameof(LatestListingsWidgetPart), part => part
            .WithDisplayName("Latest listings")
            .WithDescription("Shows the most recently published listings."));

        // Part 31: a widget is simply a content type with the "Widget" stereotype.
        await _contentDefinitionManager.AlterTypeDefinitionAsync("LatestListingsWidget", type => type
            .WithDisplayName("Latest Listings Widget")
            .Stereotype("Widget")
            .WithPart(nameof(LatestListingsWidgetPart)));

        return 2;
    }
}
