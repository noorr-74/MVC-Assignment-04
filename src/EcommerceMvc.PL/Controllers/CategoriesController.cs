using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.BLL.Models;
using EcommerceMvc.PL.Mapping;
using EcommerceMvc.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceMvc.PL.Controllers;

public class CategoriesController(ICategoryService categories) : Controller
{
    public async Task<IActionResult> Index()
        => View((await categories.GetAllAsync()).Select(c => c.ToViewModel()).ToList());

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var category = await categories.GetWithProductsAsync(id.Value);
        return category is null ? NotFound() : View(category.ToViewModel());
    }

    public IActionResult Create() => View(new CategoryViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await categories.CreateAsync(model.Name);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = $"Category '{result.Value!.Name}' was created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var category = await categories.GetByIdAsync(id.Value);
        return category is null ? NotFound() : View(category.ToViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var result = await categories.UpdateAsync(id, model.Name);
        if (result.Kind == ErrorKind.NotFound) return NotFound();
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
            return View(model);
        }

        TempData["Success"] = $"Category '{model.Name}' was updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var category = await categories.GetWithProductsAsync(id.Value);
        return category is null ? NotFound() : View(category.ToViewModel());
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await categories.GetByIdAsync(id);
        if (category is null) return NotFound();

        var result = await categories.DeleteAsync(id);
        if (result.Succeeded)
            TempData["Success"] = $"Category '{category.Name}' was deleted.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}
