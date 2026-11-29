using Microsoft.AspNetCore.Mvc;

namespace RecipeBox.Controllers;

public class CollectionsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}