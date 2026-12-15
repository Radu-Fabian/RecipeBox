using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

public class ApplicationUserController : Controller
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private const long MaxProfileImageSizeBytes = 5 * 1024 * 1024;
    private const string ProfileImagesRelativePrefix = "/images/profiles/";

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public ApplicationUserController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _env = env;
    }

    [Authorize]
    public async Task<IActionResult> Index(string? tab = null)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var viewModel = await BuildProfileViewModelAsync(user, isOwnProfile: true, viewerUserId: user.Id, activeTab: tab);
        return View("Profile", viewModel);
    }

    public async Task<IActionResult> Show(string id, string? tab = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        var isOwnProfile = string.Equals(currentUserId, user.Id, StringComparison.Ordinal);

        var viewModel = await BuildProfileViewModelAsync(user, isOwnProfile, viewerUserId: currentUserId, activeTab: tab);
        return View("Profile", viewModel);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var viewModel = new EditProfileViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            About = user.About,
            CurrentProfileImageUrl = user.ProfileImageUrl
        };

        return View(viewModel);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        model.FirstName = model.FirstName?.Trim() ?? string.Empty;
        model.LastName = model.LastName?.Trim() ?? string.Empty;
        model.About = string.IsNullOrWhiteSpace(model.About) ? null : model.About.Trim();

        if (string.IsNullOrWhiteSpace(model.FirstName) &&
            !(ModelState.TryGetValue(nameof(model.FirstName), out var firstEntry) && firstEntry.Errors.Count > 0))
        {
            ModelState.AddModelError(nameof(model.FirstName), "First name is required.");
        }

        if (string.IsNullOrWhiteSpace(model.LastName) &&
            !(ModelState.TryGetValue(nameof(model.LastName), out var lastEntry) && lastEntry.Errors.Count > 0))
        {
            ModelState.AddModelError(nameof(model.LastName), "Last name is required.");
        }

        var hasNewImage = model.ProfileImageFile is { Length: > 0 };
        if (hasNewImage)
        {
            var extension = Path.GetExtension(model.ProfileImageFile!.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    nameof(model.ProfileImageFile),
                    "Invalid image format (accepted: jpg, jpeg, png, webp, gif).");
            }
            else if (model.ProfileImageFile.Length > MaxProfileImageSizeBytes)
            {
                ModelState.AddModelError(
                    nameof(model.ProfileImageFile),
                    "Profile picture must be 5 MB or smaller.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.CurrentProfileImageUrl = user.ProfileImageUrl;
            return View(model);
        }

        var oldImageUrl = user.ProfileImageUrl;
        string? newlySavedImageUrl = null;

        if (hasNewImage)
        {
            newlySavedImageUrl = await SaveProfileImageAsync(model.ProfileImageFile!);
            if (newlySavedImageUrl is null)
            {
                ModelState.AddModelError(
                    nameof(model.ProfileImageFile),
                    "Invalid image format (accepted: jpg, jpeg, png, webp, gif).");
                model.CurrentProfileImageUrl = user.ProfileImageUrl;
                return View(model);
            }

            user.ProfileImageUrl = newlySavedImageUrl;
        }
        else if (model.RemoveProfileImage)
        {
            user.ProfileImageUrl = null;
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.About = model.About;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            if (newlySavedImageUrl is not null)
            {
                DeleteLocalProfileImage(newlySavedImageUrl);
            }

            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.CurrentProfileImageUrl = oldImageUrl;
            return View(model);
        }

        if (!string.Equals(oldImageUrl, user.ProfileImageUrl, StringComparison.Ordinal))
        {
            DeleteLocalProfileImage(oldImageUrl);
        }

        TempData["StatusMessage"] = "Your profile has been updated!";
        return RedirectToAction(nameof(Index));
    }

    private async Task<UserProfileViewModel> BuildProfileViewModelAsync(
        ApplicationUser user,
        bool isOwnProfile,
        string? viewerUserId,
        string? activeTab = null)
    {
        var postedRecipes = await _db.Recipes
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.Votes)
            .Where(r => r.UserId == user.Id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var collectionsQuery = _db.Collections
            .AsNoTracking()
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe)
                    .ThenInclude(r => r!.Category)
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe)
                    .ThenInclude(r => r!.Votes)
            .Where(c => c.UserId == user.Id);

        if (!isOwnProfile && !User.IsInRole(Roles.Admin))
        {
            collectionsQuery = collectionsQuery.Where(c => c.IsPublic);
        }

        var savedCollections = await collectionsQuery
            .OrderBy(c => c.Name)
            .ToListAsync();

        return new UserProfileViewModel
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            ProfileImageUrl = user.ProfileImageUrl,
            About = user.About,
            IsOwnProfile = isOwnProfile,
            ViewerUserId = viewerUserId,
            ActiveTab = string.Equals(activeTab, "saved", StringComparison.OrdinalIgnoreCase) ? "saved" : "posted",
            PostedRecipes = postedRecipes,
            SavedCollections = savedCollections
        };
    }

    private async Task<string?> SaveProfileImageAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(extension))
        {
            return null;
        }

        var uploadFolder = Path.Combine(_env.WebRootPath, "images", "profiles");
        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadFolder, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"{ProfileImagesRelativePrefix}{fileName}";
    }

    private void DeleteLocalProfileImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) ||
            !imageUrl.StartsWith(ProfileImagesRelativePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = imageUrl[ProfileImagesRelativePrefix.Length..];
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Contains('/') ||
            fileName.Contains('\\') ||
            fileName.Contains(".."))
        {
            return;
        }

        var filePath = Path.Combine(_env.WebRootPath, "images", "profiles", fileName);
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }
}
