using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    private readonly IRentalService _rentalService;

    public CustomerController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _rentalService.GetCustomerListAsync();
        return View(customers);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Memberships = await _rentalService.GetMembershipSelectListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            ViewBag.Memberships = await _rentalService.GetMembershipSelectListAsync();
            return View(c);
        }

        await _rentalService.CreateCustomerAsync(c);
        return RedirectToAction(nameof(Index));
    }
}