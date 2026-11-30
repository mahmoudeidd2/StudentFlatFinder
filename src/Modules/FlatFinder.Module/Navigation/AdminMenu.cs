using FlatFinder.Module.Permissions;
using Microsoft.Extensions.Localization;
using OrchardCore.Navigation;

namespace FlatFinder.Module.Navigation;

// Part 37: adds "Content > Review moderation" to the admin menu.
// The item is only visible to users who have the ModerateReviews permission.
public sealed class AdminMenu : AdminNavigationProvider
{
    internal readonly IStringLocalizer S;

    public AdminMenu(IStringLocalizer<AdminMenu> stringLocalizer)
    {
        S = stringLocalizer;
    }

    protected override ValueTask BuildAsync(NavigationBuilder builder)
    {
        builder
            .Add(S["Content"], content => content
                .Add(S["Review moderation"], "100", moderation => moderation
                    .Id("flatfinder-moderation")
                    .Action("Index", "Moderation", "FlatFinder.Module")
                    .Permission(FlatFinderPermissions.ModerateReviews)
                    .LocalNav()
                )
            );

        return ValueTask.CompletedTask;
    }
}
