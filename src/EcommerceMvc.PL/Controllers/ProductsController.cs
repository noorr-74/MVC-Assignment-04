using EcommerceMvc.BLL.Interfaces;
using EcommerceMvc.BLL.Models;
using EcommerceMvc.DAL.Models;
using EcommerceMvc.PL.Mapping;
using EcommerceMvc.PL.Utilities;
using EcommerceMvc.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceMvc.PL.Controllers;

public class ProductsController(IProductService products, ICategoryService categories, IImageStorage images)
    : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, string? sort, int page = 1)
    {
        var paged = await products.GetPagedAsync(new ProductQuery
        {
            Search = search,
            CategoryId = categoryId,
            Sort = sort,
            Page = page
        });

        // Asked for a page that no longer exists (e.g. after a delete): go to the last one.
        if (paged.Page > paged.TotalPages)
            return RedirectToAction(nameof(Index), new { search, categoryId, sort, page = paged.TotalPages });

        return View(new ProductListViewModel
        {
            Items = paged.Items.Select(p => p.ToViewModel()).ToList(),
            Search = search,
            CategoryId = categoryId,
            Sort = sort,
            Page = paged.Page,
            TotalPages = paged.TotalPages,
            TotalCount = paged.TotalCount,
            Categories = new SelectList(await categories.GetAllAsync(), "Id", "Name", categoryId)
        });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var product = await products.GetWithCategoryAsync(id.Value);
        return product is null ? NotFound() : View(product.ToViewModel());
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new ProductViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductViewModel model)
    {
        if (ModelState.IsValid && model.Image is not null)
        {
            model.ImagePath = await images.SaveAsync(model.Image);
            if (model.ImagePath is null)
                ModelState.AddModelError(nameof(model.Image), "This file is not a valid image.");
        }

        if (ModelState.IsValid)
        {
            var result = await products.CreateAsync(model.ToEntity());
            if (result.Succeeded)
            {
                TempData["Success"] = $"Product '{model.Name}' was created.";
                return RedirectToAction(nameof(Index));
            }

            images.Delete(model.ImagePath); // do not leave an orphan file behind
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
        }
        else
        {
            images.Delete(model.ImagePath);
        }

        model.ImagePath = null;
        await LoadCategoriesAsync(model.CategoryId);
        return View(model);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var product = await products.GetByIdAsync(id.Value);
        if (product is null) return NotFound();

        await LoadCategoriesAsync(product.CategoryId);
        return View(product.ToViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var existing = await products.GetWithCategoryAsync(id);
        if (existing is null) return NotFound();

        // The hidden field cannot be trusted: always start from what is stored.
        model.ImagePath = existing.ImagePath;

        string? newImage = null;
        if (ModelState.IsValid && model.Image is not null)
        {
            newImage = await images.SaveAsync(model.Image);
            if (newImage is null)
                ModelState.AddModelError(nameof(model.Image), "This file is not a valid image.");
        }

        if (ModelState.IsValid)
        {
            var entity = model.ToEntity();
            if (newImage is not null) entity.ImagePath = newImage;

            var result = await products.UpdateAsync(entity);
            if (result.Succeeded)
            {
                if (newImage is not null) images.Delete(existing.ImagePath);
                TempData["Success"] = $"Product '{model.Name}' was updated.";
                return RedirectToAction(nameof(Index));
            }

            if (result.Kind == ErrorKind.NotFound) { images.Delete(newImage); return NotFound(); }
            ModelState.AddModelError(result.Field ?? string.Empty, result.Error!);
        }

        images.Delete(newImage);
        await LoadCategoriesAsync(model.CategoryId);
        return View(model);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var product = await products.GetWithCategoryAsync(id.Value);
        return product is null ? NotFound() : View(product.ToViewModel());
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await products.GetByIdAsync(id);
        if (product is null) return NotFound();

        var result = await products.DeleteAsync(id);
        if (result.Succeeded)
        {
            // Soft delete keeps the row, but the picture file is no longer reachable from the UI.
            images.Delete(product.ImagePath);
            TempData["Success"] = $"Product '{product.Name}' was deleted.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selected = null)
        => ViewBag.Categories = new SelectList(await categories.GetAllAsync(), "Id", "Name", selected);
}
