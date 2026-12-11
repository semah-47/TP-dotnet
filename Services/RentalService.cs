using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services;

public class RentalService : IRentalService
{
    private readonly IGenericRepository<Customer, RentalDbContext> _customerRepo;
    private readonly IGenericRepository<MembershipType, RentalDbContext> _membershipRepo;
    private readonly IMovieRepository _movieRepo;
    private readonly IGenericRepository<Rental, RentalDbContext> _rentalRepo;

    public RentalService(
        IMovieRepository movieRepo,
        IGenericRepository<Rental, RentalDbContext> rentalRepo,
        IGenericRepository<Customer, RentalDbContext> customerRepo,
        IGenericRepository<MembershipType, RentalDbContext> membershipRepo)
    {
        _movieRepo = movieRepo;
        _rentalRepo = rentalRepo;
        _customerRepo = customerRepo;
        _membershipRepo = membershipRepo;
    }

    public async Task<(bool Success, string Message)> RentMovieAsync(int movieId, int customerId)
    {
        var movie = await _movieRepo.GetByIdAsync(movieId);
        if (movie == null)
            return (false, "Film introuvable.");

        if (!movie.IsAvailable)
            return (false, "Ce film n'est plus disponible à la location.");

        var customer = await _customerRepo.GetByIdAsync(customerId);
        if (customer == null)
            return (false, "Profil client introuvable.");

        movie.IsAvailable = false;
        _movieRepo.Update(movie);

        try
        {
            await _movieRepo.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Ce film vient tout juste d'être loué par un autre utilisateur.");
        }

        try
        {
            var rental = new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            };
            await _rentalRepo.AddAsync(rental);
            await _rentalRepo.SaveChangesAsync();

            return (true, $"Location confirmée pour \"{movie.Name}\".");
        }
        catch
        {
            movie.IsAvailable = true;
            _movieRepo.Update(movie);
            await _movieRepo.SaveChangesAsync();
            throw;
        }
    }

    public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentalRepo.Query()
            .AsNoTracking()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();

        if (rentals.Count == 0)
            return new List<RentalHistoryItemVm>();

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
        var movieTitles = await _movieRepo.Query()
            .AsNoTracking()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return rentals.Select(r => new RentalHistoryItemVm
        {
            RentalId = r.Id,
            MovieId = r.MovieId,
            MovieTitle = movieTitles.GetValueOrDefault(r.MovieId, $"Film #{r.MovieId}"),
            RentedAt = r.RentedAt
        }).ToList();
    }

    public async Task<List<CustomerListItemVM>> GetCustomerListAsync()
    {
        var queryInclude = _customerRepo.Query()
            .AsNoTracking()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name);

        Console.WriteLine("=== SQL INCLUDE ===");
        Console.WriteLine(queryInclude.ToQueryString());

        var querySelect = _customerRepo.Query()
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListItemVM
            {
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType.DiscountPercent
            });

        Console.WriteLine("=== SQL SELECT ===");
        Console.WriteLine(querySelect.ToQueryString());

        return await querySelect.ToListAsync();
    }

    public async Task<List<SelectListItem>> GetMembershipSelectListAsync()
    {
        return await _membershipRepo.Query()
            .AsNoTracking()
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
            .ToListAsync();
    }

    public async Task CreateCustomerAsync(Customer customer)
    {
        await _customerRepo.AddAsync(customer);
        await _customerRepo.SaveChangesAsync();
    }

    public async Task<int> CreateCustomerForUserAsync(string email)
    {
        var defaultMembership = await _membershipRepo.Query()
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .FirstOrDefaultAsync();

        var customer = new Customer
        {
            Name = email
                .Split('@')[0],
            Email = email,
            MembershipTypeId = defaultMembership?.Id ?? 1
        };

        await _customerRepo.AddAsync(customer);
        await _customerRepo.SaveChangesAsync();

        return customer.Id;
    }

    public async Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId)
    {
        var rental = await _rentalRepo.Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);

        if (rental == null)
            return null;

        var movie = await _movieRepo.GetByIdAsync(rental.MovieId);

        return new RentalHistoryItemVm
        {
            RentalId = rental.Id,
            MovieId = rental.MovieId,
            MovieTitle = movie?.Name ?? $"Film #{rental.MovieId}",
            RentedAt = rental.RentedAt
        };
    }
}