namespace EcommerceMvc.DAL.Models;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }

    /// <summary>Relative web path of the uploaded picture, e.g. /uploads/products/abc.jpg</summary>
    public string? ImagePath { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
