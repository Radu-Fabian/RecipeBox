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
            ownerId = LoggedUserId;
        }

        var owner = await db.Users.FindAsync(ownerId);
        if( owner is null )
            return NotFound();

        bool isOwner = (ownerId == LoggedUserId);
        var query = db.Collections
            .Include(c => c.CollectionRecipes)
            .Where(c => c.UserId == ownerId);

        if( !isOwner )
            query = query.Where(c => c.IsPublic);

        var collections = await query.OrderBy(c => c.Name).ToListAsync();
        ViewBag.IsOwner = isOwner;
        ViewBag.Owner = owner;
        return View(collections);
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
            .FirstOrDefaultAsync(c => c.Id == id);

        if( collection is null )
            return NotFound();

        bool isOwner = (collection.UserId == LoggedUserId);
        if( !collection.IsPublic && !isOwner ){
            TempData["message"] = "Aceasta colectie este privata!";
            return RedirectToAction("Index", "Recipes");
        }

        ViewBag.IsOwner = isOwner;
        return View(collection);
    }

    // GET: /Collections/New
    [HttpGet]
    public IActionResult New(){
        return View();
    }

    // POST: /Collections/New
    [HttpPost]
    public async Task<IActionResult> New(Collection collection){
        collection.UserId = LoggedUserId!;

        if( ModelState.IsValid ){
            db.Collections.Add(collection);
            await db.SaveChangesAsync();
            TempData["message"] = "Colectia a fost creata!";
            return RedirectToAction(nameof(Index));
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
            TempData["message"] = "Nu ai dreptul sa editezi aceasta colectie!";
            return RedirectToAction(nameof(Index));
        }

        return View(collection);
    }

    // POST: /Collections/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Collection requestCollection){
        var collection = await db.Collections.FindAsync(id);
        if( collection is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "Nu ai dreptul sa editezi aceasta colectie!";
            return RedirectToAction(nameof(Index));
        }

        if( ModelState.IsValid ){
            collection.Name = requestCollection.Name;
            collection.IsPublic = requestCollection.IsPublic;
            await db.SaveChangesAsync();
            TempData["message"] = "Colectia a fost actualizata!";
            return RedirectToAction(nameof(Show), new { id = collection.Id });
        }

        return View(requestCollection);
    }

    // POST: /Collections/Delete/5
    [HttpPost]
    public async Task<IActionResult> Delete(int id){
        var collection = await db.Collections.FindAsync(id);
        if( collection is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "Nu ai dreptul sa stergi aceasta colectie!";
            return RedirectToAction(nameof(Index));
        }

        db.Collections.Remove(collection);
        await db.SaveChangesAsync();
        TempData["message"] = "Colectia a fost stearsa!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Collections/AddRecipe
    [HttpPost]
    public async Task<IActionResult> AddRecipe(int collectionId, int recipeId){
        var collection = await db.Collections.FindAsync(collectionId);
        var recipe = await db.Recipes.FindAsync(recipeId);
        if( collection is null || recipe is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "Nu poti adauga retete in colectia altui utilizator!";
            return RedirectToAction("Show", "Recipes", new { id = recipeId });
        }

        bool alreadyExists = await db.CollectionRecipes
            .AnyAsync(cr => cr.CollectionId == collectionId && cr.RecipeId == recipeId);
        if( alreadyExists ){
            TempData["message"] = "Aceasta reteta este deja in colectia selectata!";
            return RedirectToAction("Show", "Recipes", new { id = recipeId });
        }

        db.CollectionRecipes.Add(new CollectionRecipe { CollectionId = collectionId, RecipeId = recipeId });
        await db.SaveChangesAsync();
        TempData["message"] = "Reteta a fost adaugata in colectie!";
        return RedirectToAction("Show", "Recipes", new { id = recipeId });
    }

    // POST: /Collections/RemoveRecipe
    [HttpPost]
    public async Task<IActionResult> RemoveRecipe(int collectionId, int recipeId){
        var collection = await db.Collections.FindAsync(collectionId);
        if( collection is null )
            return NotFound();

        if( collection.UserId != LoggedUserId ){
            TempData["message"] = "Nu ai dreptul sa modifici aceasta colectie!";
            return RedirectToAction(nameof(Index));
        }

        var collectionRecipe = await db.CollectionRecipes
            .FirstOrDefaultAsync(cr => cr.CollectionId == collectionId && cr.RecipeId == recipeId);
        if( collectionRecipe is not null ){
            db.CollectionRecipes.Remove(collectionRecipe);
            await db.SaveChangesAsync();
            TempData["message"] = "Reteta a fost eliminata din colectie!";
        }

        return RedirectToAction(nameof(Show), new { id = collectionId });
    }
}