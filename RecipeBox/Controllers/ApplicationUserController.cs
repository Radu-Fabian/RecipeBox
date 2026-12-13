using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

public class ApplicationUserController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ApplicationUserController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var viewModel = await BuildProfileViewModelAsync(user, isOwnProfile: true, viewerUserId: user.Id);
        return View("Profile", viewModel);
    }

    public async Task<IActionResult> Show(string id)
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

        var viewModel = await BuildProfileViewModelAsync(user, isOwnProfile, viewerUserId: currentUserId);
        return View("Profile", viewModel);
    }

    private async Task<UserProfileViewModel> BuildProfileViewModelAsync(
        ApplicationUser user,
        bool isOwnProfile,
        string? viewerUserId)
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

        if (!isOwnProfile)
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
            PostedRecipes = postedRecipes,
            SavedCollections = savedCollections
        };
    }
}
