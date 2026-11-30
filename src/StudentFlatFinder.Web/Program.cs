// Student Flat Finder - Orchard Core semester project (Neptun: GN2THR)
//
// This host only starts Orchard Core. Everything else lives in:
//   src/Modules/FlatFinder.Module  (C# features: part, driver, handler, index, permissions, ...)
//   src/Themes/FlatFinder.Theme    (Liquid templates, placement, CSS/JS, translations)
// The site itself (content types, roles, layers, workflows, sample content ...) is created by the
// setup recipe "Student Flat Finder" in FlatFinder.Module/Recipes/flatfinder.recipe.json.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOrchardCms();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseOrchardCore();

await app.RunAsync();
