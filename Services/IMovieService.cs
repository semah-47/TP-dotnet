using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services;

public record GenreMovieCountDto(string GenreName, int MovieCount);

public record MostRentedMovieDto(int MovieId, string MovieTitle, int RentalCount);

public interface IMovieService
{
    Task<(List<Movie> Movies, int TotalPages, int CurrentPage)> GetPagedMoviesAsync(string? sortOrder, int page,
        int pageSize);

    Task<Movie?> GetByIdWithGenreAsync(int id);
    Task<IEnumerable<Genre>> GetAllGenresAsync();
    Task CreateMovieAsync(Movie movie);
    Task UpdateMovieAsync(Movie movie);
    Task DeleteMovieAsync(int id);
    Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId);
    Task<IEnumerable<Movie>> GetAllMoviesSortedAsync();
    Task<IEnumerable<Movie>> GetByGenreIdAsync(Guid genreId);

    Task<(IEnumerable<Movie> Movies, string GeneratedSql)> GetAvailableByGenrePagedAsync(Guid genreId, int page,
        int pageSize);

    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreMovieCountDto>> GetMovieCountByGenreAsync();
    Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(Guid genreId);
    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
    Task<List<MostRentedMovieDto>> GetMostRentedMoviesAsync(int top);
    Task<List<Movie>> GetNeverRentedMoviesAsync();
    Task<double> GetAverageRentalsPerCustomerAsync();
}