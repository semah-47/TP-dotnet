using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> UserManagement()
    {
        var users = await _userManager.Users.AsNoTracking().ToListAsync();
        var model = new List<UserAdminItemVm>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            model.Add(new UserAdminItemVm
            {
                Email = user.Email ?? user.UserName ?? "",
                City = user.City,
                Roles = string.Join(", ", roles)
            });
        }

        return View(model);
    }
}