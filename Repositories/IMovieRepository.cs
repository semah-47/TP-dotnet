using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Repositories;

public interface IMovieRepository : IGenericRepository<Movie, ApplicationDbContext>
{
    Task<IEnumerable<Movie>> GetByGenreAsync(Guid genreId);
    Task<IEnumerable<Movie>> GetAvailableAsync();
    Task<Movie?> GetByIdWithGenreAsync(int id);
}