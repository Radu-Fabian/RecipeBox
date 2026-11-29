using Microsoft.AspNetCore.Mvc;

namespace RecipeBox.Controllers;

public class CommentsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}