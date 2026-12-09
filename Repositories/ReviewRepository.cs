using ASPCoreFirstApp.Models;
using MongoDB.Driver;

namespace ASPCoreFirstApp.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<MovieReview> _reviews;

    public ReviewRepository(IMongoDatabase database)
    {
        _reviews = database.GetCollection<MovieReview>("Reviews");
    }

    public async Task<List<MovieReview>> GetByMovieIdAsync(int movieId)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(MovieReview review)
    {
        await _reviews.InsertOneAsync(review);
    }

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await GetByMovieIdAsync(movieId);
        return reviews.Count == 0 ? 0 : reviews.Average(r => r.Rating);
    }
}