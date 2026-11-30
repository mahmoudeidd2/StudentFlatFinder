# Student Flat Finder

Orchard Core semester project · Óbuda University · Neptun: **GN2THR**

A moderated housing board for students in Budapest: verified flat listings, landlord profiles with
student reviews (approved by a moderator), viewing requests, search, and English/Hungarian content.

## Run it

Requirements: **.NET 10 SDK** (check with `dotnet --list-sdks`).

```bash
cd StudentFlatFinder
dotnet run --project src/StudentFlatFinder.Web
```

Open the URL shown in the terminal (usually `https://localhost:5001`) and fill in the setup screen:

| Field | Value |
|---|---|
| Site name | Student Flat Finder |
| Recipe | **Student Flat Finder** |
| Database | SQLite |
| Admin user | your own username / email / password |

The recipe creates everything: content types, sample listings, users, roles, layers, workflows,
queries, the search index and the EN/HU pages.

To start again from zero, stop the app and delete `src/StudentFlatFinder.Web/App_Data`.

## Demo accounts (password for all: `FlatFinder123!`)

| User | Role | What to show |
|---|---|---|
| `student` | Student | Request a viewing on a listing, write a review on a landlord page |
| `anna` / `peter` | Landlord | Admin shows only their own listings (EditOwn / PublishOwn permissions) |
| `moderator` | Moderator | Admin › Content › **Review moderation** (approve / reject), Audit Trail |
| your admin | Administrator | Everything |

## Project structure

```
src/
  StudentFlatFinder.Web/        Host app (Orchard Core CMS + references to the module and theme)
  Modules/FlatFinder.Module/    C# module (Parts 26-40) + setup recipe (Parts 1-18)
  Themes/FlatFinder.Theme/      Liquid theme (Parts 19-25)
```

## Course features (Dojo Course 3) and where they are

| Part | Feature | Where |
|---|---|---|
| 1-2 | Setup from a recipe | `Modules/FlatFinder.Module/Recipes/flatfinder.recipe.json` |
| 3 | Content types, parts, fields | Listing, Landlord, Review, ViewingRequest, ContactMessage, Page, HousingGuide, GuideArticle, FaqItem |
| 4 | Pages with Flow part and widgets | Home, About, Contact pages |
| 5 | Modules and themes | FlatFinder.Module, FlatFinder.Theme |
| 6 | Users, roles, permissions, registration | Student, Landlord, Moderator roles; demo users; sign-up page |
| 7 | Taxonomies | Districts (`/districts`), Amenities |
| 8 | Layers and widgets | Always (footer), Homepage (hero), Authenticated / Anonymous (call to action) |
| 9 | Menus | Main menu (front end), "Flat Finder" admin menu |
| 10 | Media Library, shortcodes | Listing photos, `[image]` shortcode in a guide article, resized images |
| 11 | Search and indexing | Lucene index "Search", `/search` |
| 12 | Workflows and Liquid | 4 workflows (contact form, new users become Students, viewing request, review submitted) |
| 13 | Forms | Contact page form (Form, Input, TextArea, Button widgets) |
| 14 | Audit Trail | Listing / Landlord / Review changes, logins |
| 15 | Deployment | Deployment plan "Flat Finder export" |
| 16 | Lists, Bag, queries | Housing guide (ListPart + BagPart FAQ); SQL queries ListingsByLandlord, ReviewsByLandlord, BudgetListings; Lucene query NewestListings |
| 17 | Multi-tenancy | Tenants feature enabled (Admin › Multi-Tenancy) |
| 18 | Content localization | Home and About in EN + HU, language switcher |
| 19 | Solution structure | Host + module + theme projects |
| 20-21 | Layout, shapes, template localization | `Views/Layout.liquid`, `Localization/hu-HU.po` |
| 22 | Template overrides | `Content-Listing.liquid`, `Content-Landlord.liquid`, ... |
| 23 | Ad-hoc shapes | `ListingCard`, `RatingStars` (theme), `ReviewForm` (module) |
| 24 | Static resources | `ResourceManagementOptionsConfiguration.cs`, `wwwroot/css`, `wwwroot/js` |
| 25 | Placement | `placement.json` (local Sidebar zone, hidden fields) |
| 26 | Dependency injection, services | `Services/ListingService.cs`, `Startup.cs` |
| 27 | Media file store from code | `ListingService.GetPlaceholderImageUrlAsync` |
| 28 | Content part in code + migrations | `Models/ListingPart.cs`, `Migrations.cs` |
| 29 | Display driver and editor | `Drivers/ListingPartDisplayDriver.cs`, `Views/ListingPart*.cshtml` |
| 30 | Handlers | `Handlers/ListingPartHandler.cs`, `Handlers/ReviewDisplayTextHandler.cs` |
| 31 | Custom widget | `LatestListingsWidget` (on the home page) |
| 32 | Index table and queries | `Indexes/ListingPartIndex.cs`, `/listings` filters |
| 33 | Filters, injecting shapes | `Filters/ScamWarningFilter.cs` (banner on every page) |
| 34 | Event handlers | `Events/LoginGreeting.cs` |
| 35-36 | Authorization, custom permissions | `Permissions/FlatFinderPermissions.cs`, checks in controllers and driver |
| 37 | Admin menu from code | `Navigation/AdminMenu.cs` + `Controllers/ModerationController.cs` |
| 38 | Background task | `BackgroundTasks/ListingExpiryBackgroundTask.cs` (Admin › Configuration › Tasks) |
| 39 | Caching | `IMemoryCache` + `ISignal` in `ListingService`, signalled by `ListingPartHandler` |
| 40 | Performance | Index-table queries, one-query batch loading, caching, minified assets |
