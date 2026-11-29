using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
namespace RecipeBox.Controllers;

public class RecipesController : Controller
{
    // GET
    private readonly ApplicationDbContext db;
    public RecipesController(ApplicationDbContext context) { db = context; }
    
    public IActionResult Index()
    {
        var recipes = db.Recipes.Include(e => e.Category).ToList;
        ViewBag.Recipes = recipes;
        return View();
    }
}