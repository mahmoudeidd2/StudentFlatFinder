using System.ComponentModel.DataAnnotations;

namespace FlatFinder.Module.ViewModels;

public class ViewingRequestInput
{
    [Required, StringLength(80)]
    public string Name { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    public DateTime? PreferredDate { get; set; }

    [StringLength(1000)]
    public string Message { get; set; }
}

public class ReviewInput
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [Required, StringLength(1500, MinimumLength = 10)]
    public string Comment { get; set; }
}
