using System.ComponentModel.DataAnnotations;
using EcommerceMvc.PL.Utilities;

namespace EcommerceMvc.PL.ViewModels;

public class ProductViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a name.")]
    [StringLength(150, ErrorMessage = "The name can be at most 150 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "The description can be at most 1000 characters.")]
    public string? Description { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "The price must be between 0.01 and 1,000,000.")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Display(Name = "Category")]
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    /// <summary>The file picked in the form (optional).</summary>
    [Display(Name = "Picture")]
    [AllowedImage(maxSizeKb: 2048)]
    public IFormFile? Image { get; set; }

    /// <summary>The picture that is already saved.</summary>
    public string? ImagePath { get; set; }
}
