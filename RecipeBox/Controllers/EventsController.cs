using RecipeBox.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;

namespace RecipeBox.Controllers;

// TODO (exercițiul 10): după adăugarea proprietăților DbSet în ApplicationDbContext (exercițiul 6)
// și a proprietăților de navigare în modele (exercițiul 5), se decomentează metodele marcate
// și se completează locurile marcate cu TODO.
public class EventsController : Controller
{
    private readonly ApplicationDbContext db;

    public EventsController(ApplicationDbContext context)
    {
        db = context;
    }

    // Se afișează lista tuturor evenimentelor, împreună cu categoria
    // din care fac parte, în ordinea în care au loc
    // HttpGet implicit
    [HttpGet]
    public IActionResult Index()
    {
        // TODO: se preiau evenimentele împreună cu categoria (Include), ordonate după dată,
        // și se trimit către View prin ViewBag.Events

        //ViewBag.Events = events;
        // SAU
        /*
        var events = from ev in db.Events.Include("Category")
                     orderby ev.Date
                     select ev;
        */

        return View();
    }

    /*

    // Se afișează un singur eveniment în funcție de id-ul său,
    // împreună cu categoria din care face parte
    // În plus, sunt preluate și toate recenziile asociate evenimentului
    // HttpGet implicit
    public IActionResult Show(int id)
    {
        Event? ev = db.Events
                      .Include(e => e.Category)
                      .Include(e => e.Reviews)
                      .Where(e => e.Id == id)
                      .FirstOrDefault();

        // FirstOrDefault returnează null dacă nu există evenimentul cu id-ul dat
        if (ev is null)
        {
            return NotFound();
        }

        ViewBag.Event = ev;

        ViewBag.Category = ev.Category;

        return View();
    }

    // Se afișează formularul în care se completează datele unui eveniment,
    // împreună cu selectarea categoriei din care face parte
    // HttpGet implicit
    public IActionResult New()
    {
        var categories = from categ in db.Categories
                         select categ;

        ViewBag.Categories = categories;

        return View();
    }

    // Se adaugă evenimentul în baza de date
    [HttpPost]
    public IActionResult New(Event ev)
    {
        try
        {
            db.Events.Add(ev);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        catch (Exception)
        {
            return RedirectToAction("New");
        }
    }

    // Se editează un eveniment existent în baza de date, împreună cu categoria din care face parte
    // Categoria se selectează dintr-un dropdown
    // HttpGet implicit
    // Se afișează formularul împreună cu datele evenimentului din baza de date
    public IActionResult Edit(int id)
    {
        // TODO: se preia evenimentul (împreună cu categoria) și lista categoriilor,
        // care se trimit către View prin ViewBag.Event, ViewBag.Category și ViewBag.Categories

        return View();
    }

    // Se adaugă evenimentul modificat în baza de date
    [HttpPost]
    public IActionResult Edit(int id, Event requestEvent)
    {
        // TODO: se caută evenimentul cu id-ul primit

        try
        {
            // TODO: se copiază valorile din requestEvent și se salvează modificările

            return RedirectToAction("Index");
        }
        catch (Exception)
        {
            // id-ul se transmite ca valoare de rută: /Events/Edit/{id}
            return RedirectToAction("Edit", new { id });
        }
    }

    // Se șterge un eveniment din baza de date
    [HttpPost]
    public IActionResult Delete(int id)
    {
        Event? ev = db.Events.Find(id);

        if (ev is null)
        {
            return NotFound();
        }

        db.Events.Remove(ev);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    */
}
