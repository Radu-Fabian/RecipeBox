using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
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

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? categoryId, string sortBy = "recent", int page = 1){
        int perPage = 6;

        var query = db.Recipes
            .Include(r => r.Category)
            .Include(r => r.Votes)
            .AsQueryable();

        if( !string.IsNullOrWhiteSpace(search) ){
            search = search.Trim();
            query = query.Where(r =>
                r.Title.Contains(search) ||
                r.Description.Contains(search) ||
                r.Ingredients.Any(i => i.Contains(search)) ||
                (r.Category != null && r.Category.Name.Contains(search))
            );
        }

        if( categoryId.HasValue && categoryId.Value > 0 )
            query = query.Where(r => r.CategoryId == categoryId.Value);

        query = sortBy == "popular"
            ? query.OrderByDescending(r => r.Votes!.Count).ThenByDescending(r => r.CreatedAt)
            : query.OrderByDescending(r => r.CreatedAt);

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

        ViewBag.IsAuthor = IsRecipeAuthor(recipe);
        ViewBag.IsAdmin = User.IsInRole(Roles.Admin);
        ViewBag.HasVoted = LoggedUserId is not null && recipe.Votes!.Any(v => v.UserId == LoggedUserId);

        if( LoggedUserId is not null ){
            ViewBag.UserCollections = await db.Collections
                .Where(c => c.UserId == LoggedUserId)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        return View(recipe);
    }

    [HttpGet]
    public async Task<IActionResult> New(){
        await LoadCategoriesAsync();
        return View(new Recipe());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> New(Recipe recipe, IFormFile? imageFile, IFormFile? videoFile){
        await ValidateRecipeSubmissionAsync(recipe);

        bool hasImageFile = imageFile is not null && imageFile.Length > 0;
        if( hasImageFile ){
            if( !IsAllowedMediaFile(imageFile!, AllowedImageExtensions) )
                ModelState.AddModelError(nameof(recipe.ImageUrl), "Invalid image format (accepted: jpg, png, webp, gif).");
            else if( imageFile!.Length > MaxImageSizeBytes )
                ModelState.AddModelError(nameof(recipe.ImageUrl), "Image file size cannot exceed 10 MB.");
        }

        bool hasVideoFile = videoFile is not null && videoFile.Length > 0;
        string? normalizedVideoUrl = null;
        if( hasVideoFile ){
            if( !IsAllowedMediaFile(videoFile!, AllowedVideoExtensions) )
                ModelState.AddModelError(nameof(recipe.VideoUrl), "Invalid video format (accepted: mp4, webm, ogg).");
            else if( videoFile!.Length > MaxVideoSizeBytes )
                ModelState.AddModelError(nameof(recipe.VideoUrl), "Video file size cannot exceed 25 MB.");
        }
        else if( !string.IsNullOrWhiteSpace(recipe.VideoUrl) ){
            if( !TryNormalizeVideoUrl(recipe.VideoUrl, existingLocalVideoUrl: null, out normalizedVideoUrl) )
                ModelState.AddModelError(nameof(recipe.VideoUrl), "Please provide a valid YouTube link or upload a video file.");
        }

        if( ModelState.IsValid ){
            string? savedImageUrl = hasImageFile
                ? await SaveMediaFileAsync(imageFile!, "images", AllowedImageExtensions)
                : null;

            string? savedVideoUrl = hasVideoFile
                ? await SaveMediaFileAsync(videoFile!, "videos", AllowedVideoExtensions)
                : normalizedVideoUrl;

            var newRecipe = new Recipe{
                UserId = LoggedUserId!,
                Title = recipe.Title.Trim(),
                Description = recipe.Description.Trim(),
                Ingredients = recipe.Ingredients
                    .Where(i => !string.IsNullOrWhiteSpace(i))
                    .Select(i => i.Trim())
                    .ToList(),
                PrepTimeMinutes = recipe.PrepTimeMinutes,
                Servings = recipe.Servings,
                CategoryId = recipe.CategoryId,
                ImageUrl = savedImageUrl,
                VideoUrl = savedVideoUrl,
                CreatedAt = DateTime.Now
            };

            db.Recipes.Add(newRecipe);
            await db.SaveChangesAsync();
            TempData["message"] = "The recipe has been published!";
            return RedirectToAction(nameof(Show), new { id = newRecipe.Id });
        }

        recipe.ImageUrl = null;
        await LoadCategoriesAsync(recipe.CategoryId);
        return View(recipe);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id){
        var recipe = await db.Recipes.FindAsync(id);
        if( recipe is null )
            return NotFound();

        if( !IsRecipeAuthor(recipe) ){
            TempData["message"] = "You do not have permission to edit this recipe!";
            return RedirectToAction(nameof(Show), new { id = recipe.Id });
        }

        await LoadCategoriesAsync(recipe.CategoryId);
        return View(recipe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Recipe requestRecipe, IFormFile? imageFile, IFormFile? videoFile){
        var recipe = await db.Recipes.FindAsync(id);
        if( recipe is null )
            return NotFound();

        if( !IsRecipeAuthor(recipe) ){
            TempData["message"] = "You do not have permission to edit this recipe!";
            return RedirectToAction(nameof(Show), new { id = recipe.Id });
        }

        await ValidateRecipeSubmissionAsync(requestRecipe);

        bool hasImageFile = imageFile is not null && imageFile.Length > 0;
        if( hasImageFile ){
            if( !IsAllowedMediaFile(imageFile!, AllowedImageExtensions) )
                ModelState.AddModelError(nameof(requestRecipe.ImageUrl), "Invalid image format (accepted: jpg, png, webp, gif).");
            else if( imageFile!.Length > MaxImageSizeBytes )
                ModelState.AddModelError(nameof(requestRecipe.ImageUrl), "Image file size cannot exceed 10 MB.");
        }

        bool hasVideoFile = videoFile is not null && videoFile.Length > 0;
        string? normalizedVideoUrl = null;
        if( hasVideoFile ){
            if( !IsAllowedMediaFile(videoFile!, AllowedVideoExtensions) )
                ModelState.AddModelError(nameof(requestRecipe.VideoUrl), "Invalid video format (accepted: mp4, webm, ogg).");
            else if( videoFile!.Length > MaxVideoSizeBytes )
                ModelState.AddModelError(nameof(requestRecipe.VideoUrl), "Video file size cannot exceed 25 MB.");
        }
        else if( !string.IsNullOrWhiteSpace(requestRecipe.VideoUrl) ){
            if( !TryNormalizeVideoUrl(requestRecipe.VideoUrl, existingLocalVideoUrl: recipe.VideoUrl, out normalizedVideoUrl) )
                ModelState.AddModelError(nameof(requestRecipe.VideoUrl), "Please provide a valid YouTube link or upload a video file.");
        }

        if( ModelState.IsValid ){
            if( hasImageFile )
                recipe.ImageUrl = await SaveMediaFileAsync(imageFile!, "images", AllowedImageExtensions);

            if( hasVideoFile )
                recipe.VideoUrl = await SaveMediaFileAsync(videoFile!, "videos", AllowedVideoExtensions);
            else
                recipe.VideoUrl = normalizedVideoUrl;

            recipe.Title = requestRecipe.Title.Trim();
            recipe.Description = requestRecipe.Description.Trim();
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

        requestRecipe.Id = recipe.Id;
        requestRecipe.ImageUrl = recipe.ImageUrl;
        await LoadCategoriesAsync(requestRecipe.CategoryId);
        return View(requestRecipe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id){
        var recipe = await db.Recipes.FindAsync(id);
        if( recipe is null )
            return NotFound();

        if( !CanDeleteRecipe(recipe) )
            return StatusCode(StatusCodes.Status403Forbidden);

        db.Recipes.Remove(recipe);
        await db.SaveChangesAsync();
        TempData["message"] = "The recipe has been deleted!";
        return RedirectToAction(nameof(Index));
    }

    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private static readonly string[] AllowedVideoExtensions = [".mp4", ".webm", ".ogg"];
    private const long MaxImageSizeBytes = 10 * 1024 * 1024;
    private const long MaxVideoSizeBytes = 25 * 1024 * 1024;
    private static readonly Regex YouTubeVideoIdRegex = new(@"^[A-Za-z0-9_-]{11}$", RegexOptions.Compiled);

    private bool IsRecipeAuthor(Recipe recipe) =>
        !string.IsNullOrEmpty(LoggedUserId) &&
        string.Equals(recipe.UserId, LoggedUserId, StringComparison.Ordinal);

    private bool CanDeleteRecipe(Recipe recipe) =>
        IsRecipeAuthor(recipe) || User.IsInRole(Roles.Admin);

    private async Task ValidateRecipeSubmissionAsync(Recipe recipe){
        if( string.IsNullOrWhiteSpace(recipe.Title) )
            EnsureFieldError(nameof(recipe.Title), "Recipe title is required.");

        if( string.IsNullOrWhiteSpace(recipe.Description) )
            EnsureFieldError(nameof(recipe.Description), "Instructions are required.");

        if( recipe.CategoryId < 1 ){
            EnsureFieldError(nameof(recipe.CategoryId), "Selecting a category is required.");
        }
        else if( !await db.Categories.AnyAsync(c => c.Id == recipe.CategoryId) ){
            ReplaceFieldError(nameof(recipe.CategoryId), "Please select a valid category.");
        }

        if( recipe.Ingredients is null || !recipe.Ingredients.Any(i => !string.IsNullOrWhiteSpace(i)) )
            EnsureFieldError(nameof(recipe.Ingredients), "You must add at least one ingredient.");

        ValidatePositiveIntegerField(
            nameof(recipe.PrepTimeMinutes),
            10000,
            recipe.PrepTimeMinutes,
            "Prep time is required.",
            "Prep time must be a positive integer (at least 1 minute).");

        ValidatePositiveIntegerField(
            nameof(recipe.Servings),
            1000,
            recipe.Servings,
            "Servings count is required.",
            "Servings must be a positive integer (at least 1 serving).");
    }

    private void ValidatePositiveIntegerField(
        string fieldName,
        int maxValue,
        int boundValue,
        string requiredErrorMessage,
        string invalidErrorMessage){
        if( Request is not null && Request.HasFormContentType && Request.Form.TryGetValue(fieldName, out var rawValues) ){
            var raw = rawValues.ToString().Trim();
            if( string.IsNullOrEmpty(raw) ){
                ReplaceFieldError(fieldName, requiredErrorMessage);
                return;
            }

            if( !int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) || parsed < 1 || parsed > maxValue ){
                ReplaceFieldError(fieldName, invalidErrorMessage);
            }

            return;
        }

        if( boundValue < 1 || boundValue > maxValue )
            ReplaceFieldError(fieldName, invalidErrorMessage);
    }

    private void EnsureFieldError(string fieldName, string errorMessage){
        if( !ModelState.TryGetValue(fieldName, out var entry) || entry.Errors.Count == 0 )
            ModelState.AddModelError(fieldName, errorMessage);
    }

    private void ReplaceFieldError(string fieldName, string errorMessage){
        if( ModelState.TryGetValue(fieldName, out var entry) )
            entry.Errors.Clear();

        ModelState.AddModelError(fieldName, errorMessage);
    }

    private static bool IsAllowedMediaFile(IFormFile file, string[] allowedExtensions){
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return allowedExtensions.Contains(extension);
    }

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

    private static bool TryNormalizeVideoUrl(string rawUrl, string? existingLocalVideoUrl, out string? normalizedUrl){
        normalizedUrl = null;
        var trimmed = rawUrl.Trim();
        if( string.IsNullOrEmpty(trimmed) )
            return true;

        if( !string.IsNullOrEmpty(existingLocalVideoUrl) &&
            existingLocalVideoUrl.StartsWith("/videos/", StringComparison.Ordinal) &&
            string.Equals(trimmed, existingLocalVideoUrl, StringComparison.Ordinal) ){
            normalizedUrl = existingLocalVideoUrl;
            return true;
        }

        if( !Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) ){
            return false;
        }

        var host = uri.Host.ToLowerInvariant();
        string? videoId = null;

        if( host == "youtu.be" ){
            var segments = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            if( segments.Length >= 1 )
                videoId = segments[0];
        }
        else if( host is "youtube.com" or "www.youtube.com" or "m.youtube.com" or "youtube-nocookie.com" or "www.youtube-nocookie.com" ){
            var segments = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            if( segments.Length == 1 && string.Equals(segments[0], "watch", StringComparison.OrdinalIgnoreCase) ){
                var query = QueryHelpers.ParseQuery(uri.Query);
                if( query.TryGetValue("v", out var vValues) )
                    videoId = vValues.FirstOrDefault();
            }
            else if( segments.Length >= 2 &&
                     (string.Equals(segments[0], "embed", StringComparison.OrdinalIgnoreCase) ||
                      string.Equals(segments[0], "shorts", StringComparison.OrdinalIgnoreCase)) ){
                videoId = segments[1];
            }
        }

        if( string.IsNullOrEmpty(videoId) || !YouTubeVideoIdRegex.IsMatch(videoId) )
            return false;

        normalizedUrl = $"https://www.youtube.com/embed/{videoId}";
        return true;
    }
}