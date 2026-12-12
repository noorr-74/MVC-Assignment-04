using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceMvc.PL.ViewModels;

public class ProductListViewModel
{
    public IReadOnlyList<ProductViewModel> Items { get; set; } = [];

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Sort { get; set; }

    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }

    public SelectList Categories { get; set; } = null!;

    /// <summary>Route values that keep the current filter when a link changes only the page or the sort.</summary>
    public Dictionary<string, string?> ToRouteDictionary(int? page = null, string? sort = null) => new()
    {
        ["search"] = Search,
        ["categoryId"] = CategoryId?.ToString(),
        ["sort"] = sort ?? Sort,
        ["page"] = (page ?? Page).ToString()
    };
}
