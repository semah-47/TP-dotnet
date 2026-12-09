using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Repositories;

public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Movie>> GetByGenreAsync(Guid genreId)
    {
        return await _dbSet
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Movie>> GetAvailableAsync()
    {
        return await _dbSet
            .Include(m => m.Genre)
            .Where(m => m.IsAvailable)
            .ToListAsync();
    }

    public async Task<Movie?> GetByIdWithGenreAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
    }
}