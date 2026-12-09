using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Repositories;

public interface IReviewRepository
{
    Task<List<MovieReview>> GetByMovieIdAsync(int movieId);
    Task AddAsync(MovieReview review);
    Task<double> GetAverageRatingAsync(int movieId);
}