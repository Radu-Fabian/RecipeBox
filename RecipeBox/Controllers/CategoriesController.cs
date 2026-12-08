using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

[Authorize(Roles = Roles.Admin)]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _db;

    public CategoriesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryListItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                RecipeCount = c.Recipes.Count
            })
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        var trimmedName = model.Name?.Trim() ?? string.Empty;
        model.Name = trimmedName;

        if (string.IsNullOrWhiteSpace(trimmedName) && ModelState.IsValid)
        {
            ModelState.AddModelError(nameof(model.Name), "Category name is required.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedName = trimmedName.ToLower();
        var duplicateExists = await _db.Categories
            .AnyAsync(c => c.Name.ToLower() == normalizedName);

        if (duplicateExists)
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        var category = new Category
        {
            Name = trimmedName
        };

        _db.Categories.Add(category);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        TempData["StatusMessage"] = $"Category \"{category.Name}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        var model = new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var trimmedName = model.Name?.Trim() ?? string.Empty;
        model.Name = trimmedName;

        if (string.IsNullOrWhiteSpace(trimmedName) && ModelState.IsValid)
        {
            ModelState.AddModelError(nameof(model.Name), "Category name is required.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = await _db.Categories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        var normalizedName = trimmedName.ToLower();
        var duplicateExists = await _db.Categories
            .AnyAsync(c => c.Id != id && c.Name.ToLower() == normalizedName);

        if (duplicateExists)
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        category.Name = trimmedName;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View(model);
        }

        TempData["StatusMessage"] = $"Category \"{category.Name}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var viewModel = await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDeleteViewModel
            {
                Id = c.Id,
                Name = c.Name,
                RecipeCount = c.Recipes.Count,
                AffectedRecipeTitles = c.Recipes
                    .OrderBy(r => r.Title)
                    .Select(r => r.Title)
                    .Take(5)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (viewModel is null)
        {
            return NotFound();
        }

        return View(viewModel);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        var deletedRecipeCount = await _db.Recipes
            .CountAsync(r => r.CategoryId == id);

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        TempData["StatusMessage"] = deletedRecipeCount > 0
            ? $"Category \"{category.Name}\" and {deletedRecipeCount} associated {(deletedRecipeCount == 1 ? "recipe were" : "recipes were")} deleted."
            : $"Category \"{category.Name}\" was deleted.";

        return RedirectToAction(nameof(Index));
    }
}
