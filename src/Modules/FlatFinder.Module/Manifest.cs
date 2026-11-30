using OrchardCore.Modules.Manifest;

[assembly: Module(
    Name = "Flat Finder",
    Author = "Mahmoud Eid (GN2THR)",
    Website = "https://uni-obuda.hu",
    Version = "1.0.0",
    Description = "Student Flat Finder: Listing part, moderation, viewing requests, caching and background tasks.",
    Category = "Student Flat Finder",
    Dependencies =
    [
        "OrchardCore.Contents",
        "OrchardCore.Media",
        "OrchardCore.Taxonomies",
        "OrchardCore.Users",
        "OrchardCore.Admin",
        "OrchardCore.Navigation",
    ]
)]
