namespace EcommerceMvc.DAL.Models;

/// <summary>What the product list screen asks for: filter, sort and page.</summary>
public class ProductQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }

    /// <summary>name, name_desc, price, price_desc, newest</summary>
    public string? Sort { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
}
