using RecipeBox.Models;
using Microsoft.AspNetCore.Mvc;
using RecipeBox.Data;

namespace RecipeBox.Controllers;

public class ReviewsController : Controller
{
    private readonly ApplicationDbContext db;

    public ReviewsController(ApplicationDbContext context)
    {
        db = context;
    }

    // TODO (TEMĂ): operațiile C.R.U.D. pentru recenzii (New, Edit, Delete)
}
