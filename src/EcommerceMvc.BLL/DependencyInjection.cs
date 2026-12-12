using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EcommerceMvc.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
