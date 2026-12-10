using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services;

public class MovieService : IMovieService
{
    private readonly IGenericRepository<Customer, RentalDbContext> _customerRepo;
    private readonly IGenericRepository<Genre, ApplicationDbContext> _genreRepo;
    private readonly IMovieRepository _movieRepo;
    private readonly IGenericRepository<Rental, RentalDbContext> _rentalRepo;

    public MovieService(
        IMovieRepository movieRepo,
        IGenericRepository<Genre, ApplicationDbContext> genreRepo,
        IGenericRepository<Rental, RentalDbContext> rentalRepo,
        IGenericRepository<Customer, RentalDbContext> customerRepo)
    {
        _movieRepo = movieRepo;
        _genreRepo = genreRepo;
        _rentalRepo = rentalRepo;
        _customerRepo = customerRepo;
    }

    public async Task<(List<Movie> Movies, int TotalPages, int CurrentPage)> GetPagedMoviesAsync(
        string? sortOrder, int page, int pageSize)
    {
        var moviesQuery = _movieRepo.Query().Include(m => m.Genre).AsQueryable();

        moviesQuery = sortOrder switch
        {
            "name_desc" => moviesQuery.OrderByDescending(m => m.Name),
            "id_asc" => moviesQuery.OrderBy(m => m.Id),
            "id_desc" => moviesQuery.OrderByDescending(m => m.Id),
            "genre_asc" => moviesQuery.OrderBy(m => m.Genre != null ? m.Genre.Name : string.Empty),
            "genre_desc" => moviesQuery.OrderByDescending(m => m.Genre != null ? m.Genre.Name : string.Empty),
            _ => moviesQuery.OrderBy(m => m.Name)
        };

        var totalItems = await moviesQuery.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        if (page < 1) page = 1;
        if (page > totalPages && totalPages > 0) page = totalPages;

        var movies = await moviesQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (movies, totalPages, page);
    }

    public async Task<Movie?> GetByIdWithGenreAsync(int id)
    {
        return await _movieRepo.GetByIdWithGenreAsync(id);
    }

    public async Task<IEnumerable<Genre>> GetAllGenresAsync()
    {
        return await _genreRepo.Query().OrderBy(g => g.Name).ToListAsync();
    }

    public async Task CreateMovieAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await _movieRepo.AddAsync(movie);
        await _movieRepo.SaveChangesAsync();
    }

    public async Task UpdateMovieAsync(Movie movie)
    {
        _movieRepo.Update(movie);
        await _movieRepo.SaveChangesAsync();
    }

    public async Task DeleteMovieAsync(int id)
    {
        var movie = await _movieRepo.GetByIdAsync(id);
        if (movie != null)
        {
            _movieRepo.Remove(movie);
            await _movieRepo.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId)
    {
        return await _movieRepo.GetByGenreAsync(genreId);
    }

    public async Task<IEnumerable<Movie>> GetAllMoviesSortedAsync()
    {
        return await _movieRepo.Query()
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre != null ? m.Genre.Name : string.Empty)
            .ToListAsync();
    }

    public async Task<IEnumerable<Movie>> GetByGenreIdAsync(Guid genreId)
    {
        return await _movieRepo.Query()
            .Where(m => m.GenreId == genreId)
            .ToListAsync();
    }

    public async Task<(IEnumerable<Movie> Movies, string GeneratedSql)> GetAvailableByGenrePagedAsync(
        Guid genreId, int page, int pageSize)
    {
        var query = _movieRepo.Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var sql = query.ToQueryString();
        var movies = await query.ToListAsync();
        return (movies, sql);
    }

    public async Task<List<MovieListItemVm>> GetMovieListAsync()
    {
        return await _movieRepo.Query()
            .AsNoTracking()
            .Select(m => new MovieListItemVm
            {
                Id = m.Id,
                Name = m.Name,
                GenreName = m.Genre != null ? m.Genre.Name : "Sans genre",
                IsAvailable = m.IsAvailable
            })
            .ToListAsync();
    }

    public async Task<List<GenreMovieCountDto>> GetMovieCountByGenreAsync()
    {
        return await _genreRepo.Query()
            .AsNoTracking()
            .Select(g => new GenreMovieCountDto(
                g.Name,
                g.Movies != null ? g.Movies.Count() : 0))
            .OrderByDescending(x => x.MovieCount)
            .ToListAsync();
    }

    public async Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        IQueryable<Movie> query = _movieRepo.Query().Include(m => m.Genre);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pattern = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(pattern));
        }

        if (genreId.HasValue) query = query.Where(m => m.GenreId == genreId.Value);

        if (onlyAvailable) query = query.Where(m => m.IsAvailable);

        return await query.OrderBy(m => m.Name).ToListAsync();
    }

    public async Task<bool> CanDeleteGenreAsync(Guid genreId)
    {
        return !await _movieRepo.Query().AnyAsync(m => m.GenreId == genreId);
    }

    public async Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
    {
        return await _rentalRepo.Query()
            .AsNoTracking()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync();
    }

    public async Task<List<MostRentedMovieDto>> GetMostRentedMoviesAsync(int top)
    {
        var topStats = await _rentalRepo.Query()
            .AsNoTracking()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync();

        var movieIds = topStats.Select(x => x.MovieId).ToList();

        var titles = await _movieRepo.Query()
            .AsNoTracking()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return topStats
            .Select(x => new MostRentedMovieDto(
                x.MovieId,
                titles.GetValueOrDefault(x.MovieId, $"Film #{x.MovieId}"),
                x.Count))
            .ToList();
    }

    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedMovieIds = await _rentalRepo.Query()
            .AsNoTracking()
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

        return await _movieRepo.Query()
            .Include(m => m.Genre)
            .Where(m => !rentedMovieIds.Contains(m.Id))
            .ToListAsync();
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        var counts = await _customerRepo.Query()
            .AsNoTracking()
            .Select(c => c.Rentals.Count())
            .ToListAsync();

        return counts.Count == 0 ? 0 : counts.Average();
    }
}