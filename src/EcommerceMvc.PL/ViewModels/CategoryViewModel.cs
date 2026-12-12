using System.ComponentModel.DataAnnotations;

namespace EcommerceMvc.PL.ViewModels;

public class CategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a name.")]
    [StringLength(100, ErrorMessage = "The name can be at most 100 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Only filled on the details/delete screens.</summary>
    public List<ProductViewModel> Products { get; set; } = new();
}
