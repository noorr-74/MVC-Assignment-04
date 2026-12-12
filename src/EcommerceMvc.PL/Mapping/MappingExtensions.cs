using EcommerceMvc.DAL.Models;
using EcommerceMvc.PL.ViewModels;

namespace EcommerceMvc.PL.Mapping;

public static class MappingExtensions
{
    public static CategoryViewModel ToViewModel(this Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Products = c.Products.OrderBy(p => p.Name).Select(p => p.ToViewModel()).ToList()
    };

    public static Category ToEntity(this CategoryViewModel vm) => new() { Id = vm.Id, Name = vm.Name.Trim() };

    public static ProductViewModel ToViewModel(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name,
        ImagePath = p.ImagePath
    };

    public static Product ToEntity(this ProductViewModel vm) => new()
    {
        Id = vm.Id,
        Name = vm.Name.Trim(),
        Description = string.IsNullOrWhiteSpace(vm.Description) ? null : vm.Description.Trim(),
        Price = vm.Price,
        CategoryId = vm.CategoryId,
        ImagePath = vm.ImagePath
    };
}
