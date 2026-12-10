using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

public class GenreController : Controller
{
    private readonly IGenericRepository<Genre, ApplicationDbContext> _genreRepo;
    private readonly IMovieService _movieService;

    public GenreController(IMovieService movieService, IGenericRepository<Genre, ApplicationDbContext> genreRepo)
    {
        _movieService = movieService;
        _genreRepo = genreRepo;
    }

    public async Task<IActionResult> Index()
    {
        var genres = await _movieService.GetAllGenresAsync();
        return View(genres);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre genre)
    {
        if (ModelState.IsValid)
        {
            genre.Id = Guid.NewGuid();
            await _genreRepo.AddAsync(genre);
            await _genreRepo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(genre);
    }
}