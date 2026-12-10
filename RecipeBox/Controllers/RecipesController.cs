using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

[Authorize]
public class RecipesController : Controller{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    private string? LoggedUserId => _userManager.GetUserId(User);

    public RecipesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env){
        db = context;
        _userManager = userManager;
        _env = env;
    }

    // GET: /Recipes/Index?search=ciocol&categoryId=2&sortBy=popular&page=1
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? categoryId, string sortBy = "recent", int page = 1){
        int perPage = 6;

        var query = db.Recipes
            .Include(r => r.Category)
            .Include(r => r.Votes)
            .AsQueryable();

        // 1. Cautare partiala in titlu, descriere, ingrediente si numele categoriei
        if( !string.IsNullOrWhiteSpace(search) ){
            search = search.Trim();
            query = query.Where(r =>
                r.Title.Contains(search) ||
                r.Description.Contains(search) ||
                r.Ingredients.Any(i => i.Contains(search)) ||
                (r.Category != null && r.Category.Name.Contains(search))
            );
        }

        // 2. Filtrare optionala dupa categorie
        if( categoryId.HasValue && categoryId.Value > 0 )
            query = query.Where(r => r.CategoryId == categoryId.Value);

        // 3. Ordonare: cele mai populare (dupa voturi) sau cele mai recente
        query = sortBy == "popular"
            ? query.OrderByDescending(r => r.Votes!.Count).ThenByDescending(r => r.CreatedAt)
            : query.OrderByDescending(r => r.CreatedAt);

        // 4. Paginare
        int totalItems = await query.CountAsync();
        int lastPage = (int)Math.Ceiling((double)totalItems / perPage);
        if( lastPage < 1 )
            lastPage = 1;
        if( page < 1 )
            page = 1;
        if( page > lastPage )
            page = lastPage;

        var recipes = await query
            .Skip((page - 1) * perPage)
            .Take(perPage)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.SortBy = sortBy;
        ViewBag.CurrentPage = page;
        ViewBag.LastPage = lastPage;
        ViewBag.CurrentUserId = LoggedUserId;
        await LoadCategoriesAsync(categoryId);
        return View(recipes);
    }

    // POST: /Recipes/ToggleVote
    // Acorda vot (like) sau anuleaza votul existent (unlike)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleVote(int recipeId, string? returnUrl = null){
        var recipe = await db.Recipes.FindAsync(recipeId);
        if( recipe is null )
            return NotFound();

        var existingVote = await db.Votes
            .FirstOrDefaultAsync(v => v.RecipeId == recipeId && v.UserId == LoggedUserId);

        bool isLiked;
        if( existingVote is not null ){
            db.Votes.Remove(existingVote);
            isLiked = false;
        }
        else{
            db.Votes.Add(new Vote { RecipeId = recipeId, UserId = LoggedUserId! });
            isLiked = true;
        }

        await db.SaveChangesAsync();

        bool isAjax = string.Equals(
            Request.Headers.XRequestedWith,
            "XMLHttpRequest",
            StringComparison.OrdinalIgnoreCase);

        if( isAjax ){
            int likesCount = await db.Votes.CountAsync(v => v.RecipeId == recipeId);
            return Json(new { recipeId, isLiked, likesCount });
        }

        if( !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) )
            return Redirect(returnUrl);
        return RedirectToAction(nameof(Show), new { id = recipeId });
    }

    // GET: /Recipes/Show/5
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Show(int id){
        var recipe = await db.Recipes
            .Include(r => r.User)
            .Include(r => r.Category)
            .Include(r => r.Votes)
            .Include(r => r.Comments)
                .ThenInclude(c => c.User)
            .Include(r => r.RecipeTags)
                .ThenInclude(rt => rt.Tag)
            .FirstOrDefaultAsync(r => r.Id == id);

        if( recipe is null )
            return NotFound();

        ViewBag.IsAuthor = (recipe.UserId == LoggedUserId);
        ViewBag.IsAdmin = User.IsInRole("Admin");
        ViewBag.HasVoted = LoggedUserId is not null && recipe.Votes!.Any(v => v.UserId == LoggedUserId);

        if( LoggedUserId is not null ){
            ViewBag.UserCollections = await db.Collections
                .Where(c => c.UserId == LoggedUserId)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        return View(recipe);
    }

    // GET: /Recipes/New
    [HttpGet]
    public async Task<IActionResult> New(){
        await LoadCategoriesAsync();
        return View(new Recipe());
    }

    // POST: /Recipes/New
    [HttpPost]
    public async Task<IActionResult> New(Recipe recipe, IFormFile? imageFile, IFormFile? videoFile){
        recipe.UserId = LoggedUserId!;
        recipe.CreatedAt = DateTime.Now;

        if( imageFile is not null && imageFile.Length > 0 ){
            var savedImagePath = await SaveMediaFileAsync(imageFile, "images", [".jpg", ".jpeg", ".png", ".webp", ".gif"]);
            if( savedImagePath is null )
                ModelState.AddModelError(nameof(recipe.ImageUrl), "Invalid image format (accepted: jpg, png, webp, gif).");
            else
                recipe.ImageUrl = savedImagePath;
        }

        if( videoFile is not null && videoFile.Length > 0 ){
            var savedVideoPath = await SaveMediaFileAsync(videoFile, "videos", [".mp4", ".webm", ".ogg"]);
            if( savedVideoPath is null )
                ModelState.AddModelError(nameof(recipe.VideoUrl), "Invalid video format (accepted: mp4, webm, ogg).");
            else
                recipe.VideoUrl = savedVideoPath;
        }
        else if( !string.IsNullOrWhiteSpace(recipe.VideoUrl) ){
            recipe.VideoUrl = NormalizeVideoUrl(recipe.VideoUrl);
        }

        if( ModelState.IsValid ){
            recipe.Ingredients = recipe.Ingredients
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .Select(i => i.Trim())
                .ToList();

            db.Recipes.Add(recipe);
            await db.SaveChangesAsync();
            TempData["message"] = "The recipe has been published!";
            return RedirectToAction(nameof(Show), new { id = recipe.Id });
        }

        await LoadCategoriesAsync(recipe.CategoryId);
        return View(recipe);
    }

    // GET: /Recipes/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id){
        var recipe = await db.Recipes.FindAsync(id);
        if( recipe is null )
            return NotFound();

        if( recipe.UserId != LoggedUserId ){
            TempData["message"] = "You do not have permission to edit this recipe!";
            return RedirectToAction(nameof(Show), new { id = recipe.Id });
        }

        await LoadCategoriesAsync(recipe.CategoryId);
        return View(recipe);
    }

    // POST: /Recipes/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Recipe requestRecipe, IFormFile? imageFile, IFormFile? videoFile){
        var recipe = await db.Recipes.FindAsync(id);
        if( recipe is null )
            return NotFound();

        if( recipe.UserId != LoggedUserId ){
            TempData["message"] = "You do not have permission to edit this recipe!";
            return RedirectToAction(nameof(Show), new { id = recipe.Id });
        }

        if( imageFile is not null && imageFile.Length > 0 ){
            var savedImagePath = await SaveMediaFileAsync(imageFile, "images", [".jpg", ".jpeg", ".png", ".webp", ".gif"]);
            if( savedImagePath is null )
                ModelState.AddModelError(nameof(requestRecipe.ImageUrl), "Invalid image format (accepted: jpg, png, webp, gif).");
            else
                recipe.ImageUrl = savedImagePath;
        }

        if( videoFile is not null && videoFile.Length > 0 ){
            var savedVideoPath = await SaveMediaFileAsync(videoFile, "videos", [".mp4", ".webm", ".ogg"]);
            if( savedVideoPath is null )
                ModelState.AddModelError(nameof(requestRecipe.VideoUrl), "Invalid video format (accepted: mp4, webm, ogg).");
            else
                recipe.VideoUrl = savedVideoPath;
        }
        else{
            recipe.VideoUrl = string.IsNullOrWhiteSpace(requestRecipe.VideoUrl)
                ? null
                : NormalizeVideoUrl(requestRecipe.VideoUrl);
        }

        if( ModelState.IsValid ){
            recipe.Title = requestRecipe.Title;
            recipe.Description = requestRecipe.Description;
            recipe.Ingredients = requestRecipe.Ingredients
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .Select(i => i.Trim())
                .ToList();
            recipe.PrepTimeMinutes = requestRecipe.PrepTimeMinutes;
            recipe.Servings = requestRecipe.Servings;
            recipe.CategoryId = requestRecipe.CategoryId;

            await db.SaveChangesAsync();
            TempData["message"] = "The recipe has been updated!";
            return RedirectToAction(nameof(Show), new { id = recipe.Id });
        }

        requestRecipe.ImageUrl = recipe.ImageUrl;
        await LoadCategoriesAsync(requestRecipe.CategoryId);
        return View(requestRecipe);
    }

    // POST: /Recipes/Delete/5
    [HttpPost]
    public async Task<IActionResult> Delete(int id){
        var recipe = await db.Recipes.FindAsync(id);
        if( recipe is null )
            return NotFound();

        if( recipe.UserId != LoggedUserId && !User.IsInRole("Admin") ){
            TempData["message"] = "You do not have permission to delete this recipe!";
            return RedirectToAction(nameof(Show), new { id = recipe.Id });
        }

        db.Recipes.Remove(recipe);
        await db.SaveChangesAsync();
        TempData["message"] = "The recipe has been deleted!";
        return RedirectToAction(nameof(Index));
    }

    // --- Metode ajutatoare private ---

    private async Task LoadCategoriesAsync(int? selectedCategoryId = null){
        var categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }

    private async Task<string?> SaveMediaFileAsync(IFormFile file, string folderName, string[] allowedExtensions){
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if( !allowedExtensions.Contains(extension) )
            return null;

        var uploadFolder = Path.Combine(_env.WebRootPath, folderName);
        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadFolder, fileName);

        using( var stream = new FileStream(filePath, FileMode.Create) ){
            await file.CopyToAsync(stream);
        }

        return $"/{folderName}/{fileName}";
    }

    private string NormalizeVideoUrl(string url){
        url = url.Trim();

        if( url.Contains("youtube.com/watch?v=") ){
            var videoId = url.Split("watch?v=")[1].Split('&')[0];
            return $"https://www.youtube.com/embed/{videoId}";
        }

        if( url.Contains("youtu.be/") ){
            var videoId = url.Split("youtu.be/")[1].Split('?')[0];
            return $"https://www.youtube.com/embed/{videoId}";
        }

        return url;
    }
}