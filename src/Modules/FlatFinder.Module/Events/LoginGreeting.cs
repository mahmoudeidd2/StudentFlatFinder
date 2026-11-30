using FlatFinder.Module.Services;
using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.DisplayManagement.Notify;
using OrchardCore.Users;
using OrchardCore.Users.Events;

namespace FlatFinder.Module.Events;

// Part 34: reacting to an Orchard Core event (a user logged in) by implementing its interface.
public sealed class LoginGreeting : LoginFormEventBase
{
    private readonly INotifier _notifier;
    private readonly IListingService _listingService;

    internal readonly IHtmlLocalizer H;

    public LoginGreeting(INotifier notifier, IListingService listingService, IHtmlLocalizer<LoginGreeting> htmlLocalizer)
    {
        _notifier = notifier;
        _listingService = listingService;
        H = htmlLocalizer;
    }

    public override async Task LoggedInAsync(IUser user)
    {
        var count = await _listingService.CountListingsAsync();

        await _notifier.SuccessAsync(H["Welcome back, {0}! There are {1} flats available right now.", user.UserName, count]);
    }
}
