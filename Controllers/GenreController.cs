using Microsoft.AspNetCore.Mvc;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Controllers;

public class GenreController : Controller
{
    private readonly ApplicationDbContext _db;

    public GenreController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index()
    {
        var genres = _db.Genres.ToList();
        return View(genres);
    }
    
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken] 
    public IActionResult Create(Genre genre)
    {
        if (ModelState.IsValid)
        {
            genre.Id = Guid.NewGuid();
            _db.Genres.Add(genre);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        return View(genre);
    }
}