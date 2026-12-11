using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASPCoreFirstApp.Services;

public interface IRentalService
{
    Task<(bool Success, string Message)> RentMovieAsync(int movieId, int customerId);
    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);

    Task<List<CustomerListItemVM>> GetCustomerListAsync();
    Task<List<SelectListItem>> GetMembershipSelectListAsync();
    Task CreateCustomerAsync(Customer customer);

    Task<int> CreateCustomerForUserAsync(string email);

    Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId);
}