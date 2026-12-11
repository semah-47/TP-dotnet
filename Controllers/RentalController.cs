using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentalService;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(IRentalService rentalService, UserManager<ApplicationUser> userManager)
    {
        _rentalService = rentalService;
        _userManager = userManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.CustomerId == null)
        {
            TempData["Error"] = "Aucun profil client associé à ce compte.";
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        var (success, message) = await _rentalService.RentMovieAsync(movieId, user.CustomerId.Value);
        if (!success)
        {
            TempData["Error"] = message;
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }

        TempData["Success"] = message;
        return RedirectToAction(nameof(MesLocations));
    }

    public async Task<IActionResult> MesLocations()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.CustomerId == null)
            return View(new List<RentalHistoryItemVm>());

        var history = await _rentalService.GetRentalHistoryAsync(user.CustomerId.Value);
        return View(history);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.CustomerId == null)
            return Forbid();

        var rental = await _rentalService.GetRentalDetailsAsync(id, user.CustomerId.Value);
        if (rental == null)
            return NotFound();

        return View(rental);
    }
}