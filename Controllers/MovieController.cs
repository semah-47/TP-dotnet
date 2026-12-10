using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers;

public class MovieController : Controller
{
    private readonly IGenericRepository<Customer, RentalDbContext> _customerRepo;
    private readonly IMovieService _movieService;
    private readonly IRentalService _rentalService;
    private readonly ReviewService _reviewService;

    public MovieController(
        IMovieService movieService,
        IRentalService rentalService,
        ReviewService reviewService,
        IGenericRepository<Customer, RentalDbContext> customerRepo)

    {
        _movieService = movieService;
        _rentalService = rentalService;
        _reviewService = reviewService;
        _customerRepo = customerRepo;
    }

    public async Task<IActionResult> Index(string? sortOrder, int page = 1)
    {
        var pageSize = 3;

        ViewBag.CurrentSort = sortOrder;
        ViewBag.NameSortParm = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewBag.IdSortParm = sortOrder == "id_asc" ? "id_desc" : "id_asc";
        ViewBag.GenreSortParm = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

        var (movies, totalPages, currentPage) = await _movieService.GetPagedMoviesAsync(sortOrder, page, pageSize);

        ViewBag.currentPage = currentPage;
        ViewBag.totalPages = totalPages;

        return View(movies);
    }

    public async Task<IActionResult> Create()
    {
        var genres = await _movieService.GetAllGenresAsync();
        ViewBag.Genres = new SelectList(genres, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        await _movieService.CreateMovieAsync(movie);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _movieService.GetByIdWithGenreAsync(id);
        if (movie == null) return NotFound();

        var genres = await _movieService.GetAllGenresAsync();
        ViewBag.Genres = new SelectList(genres, "Id", "Name", movie.GenreId);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        await _movieService.UpdateMovieAsync(movie);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _movieService.GetByIdWithGenreAsync(id);
        if (movie == null) return NotFound();

        return View(movie);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _movieService.DeleteMovieAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _movieService.GetByIdWithGenreAsync(id);
        if (movie == null) return NotFound();

        var reviews = await _reviewService.GetByMovieIdAsync(id);
        var avgRating = await _reviewService.GetAverageRatingAsync(id);
        var customers = await _customerRepo.Query()
            .AsNoTracking()
            .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
            .ToListAsync();

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = reviews,
            AverageRating = avgRating,
            Customers = customers
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var (success, errorMessage) = await _rentalService.RentMovieAsync(movieId, customerId);
        if (!success) TempData["Error"] = errorMessage;
        return RedirectToAction(nameof(Details), new { id = movieId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int movieId, string author, int rating, string? comment, string? tags,
        bool isSpoiler, string? language)
    {
        var review = new MovieReview
        {
            MovieId = movieId,
            Author = string.IsNullOrWhiteSpace(author) ? "Anonyme" : author,
            Rating = Math.Clamp(rating, 1, 5),
            Comment = comment,
            Tags = string.IsNullOrWhiteSpace(tags)
                ? new List<string>()
                : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
            IsSpoiler = isSpoiler ? true : null,
            Language = string.IsNullOrWhiteSpace(language) ? null : language
        };

        await _reviewService.AddReviewAsync(review);
        return RedirectToAction(nameof(Details), new { id = movieId });
    }
}