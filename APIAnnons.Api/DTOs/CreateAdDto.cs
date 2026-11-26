using System.ComponentModel.DataAnnotations;

namespace APIAnnons.Api.DTOs;

// Input shape for creating an ad: validation rules run before the controller code
public class CreateAdDto
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000")]
    public decimal Price { get; set; }

    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [StringLength(100)]
    public string Location { get; set; } = string.Empty;
}