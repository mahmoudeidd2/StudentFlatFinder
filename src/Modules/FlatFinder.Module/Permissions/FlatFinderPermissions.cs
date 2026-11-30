using OrchardCore;
using OrchardCore.Security.Permissions;

namespace FlatFinder.Module.Permissions;

// Part 36: custom permissions. They appear on every role's edit page under "Flat Finder".
public sealed class FlatFinderPermissions : IPermissionProvider
{
    public static readonly Permission ModerateReviews =
        new("ModerateReviews", "Approve or reject reviews written by students");

    public static readonly Permission SubmitReviews =
        new("SubmitReviews", "Write reviews about landlords");

    public static readonly Permission RequestViewings =
        new("RequestViewings", "Send viewing requests for listings");

    private readonly IEnumerable<Permission> _allPermissions =
    [
        ModerateReviews,
        SubmitReviews,
        RequestViewings,
    ];

    public Task<IEnumerable<Permission>> GetPermissionsAsync()
        => Task.FromResult(_allPermissions);

    // Default permissions for built-in roles. The "Student" role gets SubmitReviews from the recipe.
    public IEnumerable<PermissionStereotype> GetDefaultStereotypes() =>
    [
        new PermissionStereotype
        {
            Name = OrchardCoreConstants.Roles.Administrator,
            Permissions = _allPermissions,
        },
        new PermissionStereotype
        {
            Name = OrchardCoreConstants.Roles.Moderator,
            Permissions = [ModerateReviews],
        },
        new PermissionStereotype
        {
            Name = OrchardCoreConstants.Roles.Authenticated,
            Permissions = [RequestViewings],
        },
    ];
}
