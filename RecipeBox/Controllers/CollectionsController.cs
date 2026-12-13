using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

[Authorize]
public class CollectionsController : Controller{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    private string? LoggedUserId => _userManager.GetUserId(User);

    public CollectionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager){
        db = context;
        _userManager = userManager;
    }

    // GET: /Collections/Index sau /Collections/Index?ownerId=xyz
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Index(string? ownerId){
        if( string.IsNullOrEmpty(ownerId) ){
            if( LoggedUserId is null )
                return Challenge(); // Redirectioneaza catre Login

            return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });
        }

        if( ownerId == LoggedUserId )
            return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });

        var owner = await db.Users.FindAsync(ownerId);
        if( owner is null )
            return NotFound();

        return RedirectToAction("Show", "ApplicationUser", new { id = ownerId, tab = "saved" });
    }

    // GET: /Collections/Show/5
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Show(int id){
        var collection = await db.Collections
            .Include(c => c.User)
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe)
                    .ThenInclude(r => r!.Category)
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe)
                    .ThenInclude(r => r!.Votes)
            .FirstOrDefaultAsync(c => c.Id == id);

        if( collection is null )
            return NotFound();

        bool isOwner = (collection.UserId == LoggedUserId);
        if( !collection.IsPublic && !isOwner ){
            TempData["message"] = "This collection is private!";
            return RedirectToAction("Index", "Recipes");
        }

        ViewBag.IsOwner = isOwner;
        ViewBag.CurrentUserId = LoggedUserId;
        return View(collection);
    }

    // GET: /Collections/New
    [HttpGet]
    public IActionResult New(){
        return View();
    }

    // POST: /Collections/New
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> New(Collection collection){
        collection.UserId = LoggedUserId!;
        ModelState.Remove(nameof(Collection.UserId));

        if( ModelState.IsValid ){
            collection.Name = collection.Name.Trim();
            db.Collections.Add(collection);
            await db.SaveChangesAsync();
            TempData["message"] = "The collection has been created!";
            return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });
        }

        return View(collection);
    }

    // GET: /Collections/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id){
        var collection = await db.Collections.FindAsync(id);
        if( collection is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "You do not have permission to edit this collection!";
            return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });
        }

        return View(collection);
    }

    // POST: /Collections/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Collection requestCollection){
        var collection = await db.Collections.FindAsync(id);
        if( collection is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "You do not have permission to edit this collection!";
            return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });
        }

        ModelState.Remove(nameof(Collection.UserId));

        if( ModelState.IsValid ){
            collection.Name = requestCollection.Name.Trim();
            collection.IsPublic = requestCollection.IsPublic;
            await db.SaveChangesAsync();
            TempData["message"] = "The collection has been updated!";
            return RedirectToAction(nameof(Show), new { id = collection.Id });
        }

        requestCollection.Id = collection.Id;
        return View(requestCollection);
    }

    // POST: /Collections/Delete/5
    [HttpPost]
    public async Task<IActionResult> Delete(int id){
        var collection = await db.Collections.FindAsync(id);
        if( collection is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "You do not have permission to delete this collection!";
            return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });
        }

        db.Collections.Remove(collection);
        await db.SaveChangesAsync();
        TempData["message"] = "The collection has been deleted!";
        return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });
    }

    // POST: /Collections/AddRecipe
    [HttpPost]
    public async Task<IActionResult> AddRecipe(int collectionId, int recipeId){
        var collection = await db.Collections.FindAsync(collectionId);
        var recipe = await db.Recipes.FindAsync(recipeId);
        if( collection is null || recipe is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "You cannot add recipes to another user's collection!";
            return RedirectToAction("Show", "Recipes", new { id = recipeId });
        }

        bool alreadyExists = await db.CollectionRecipes
            .AnyAsync(cr => cr.CollectionId == collectionId && cr.RecipeId == recipeId);
        if( alreadyExists ){
            TempData["message"] = "This recipe is already in the selected collection!";
            return RedirectToAction("Show", "Recipes", new { id = recipeId });
        }

        db.CollectionRecipes.Add(new CollectionRecipe { CollectionId = collectionId, RecipeId = recipeId });
        await db.SaveChangesAsync();
        TempData["message"] = "The recipe has been added to the collection!";
        return RedirectToAction("Show", "Recipes", new { id = recipeId });
    }

    // POST: /Collections/RemoveRecipe
    [HttpPost]
    public async Task<IActionResult> RemoveRecipe(int collectionId, int recipeId){
        var collection = await db.Collections.FindAsync(collectionId);
        if( collection is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "You do not have permission to modify this collection!";
            return RedirectToAction("Index", "ApplicationUser", new { tab = "saved" });
        }

        var collectionRecipe = await db.CollectionRecipes
            .FirstOrDefaultAsync(cr => cr.CollectionId == collectionId && cr.RecipeId == recipeId);
        if( collectionRecipe is not null ){
            db.CollectionRecipes.Remove(collectionRecipe);
            await db.SaveChangesAsync();
            TempData["message"] = "The recipe has been removed from the collection!";
        }

        return RedirectToAction(nameof(Show), new { id = collectionId });
    }
}