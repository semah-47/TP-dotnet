using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;

namespace ASPCoreFirstApp.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async Task<List<MovieReview>> GetByMovieIdAsync(int movieId)
    {
        return await _reviewRepository.GetByMovieIdAsync(movieId);
    }

    public async Task AddReviewAsync(MovieReview review)
    {
        review.CreatedAt = DateTime.UtcNow;
        await _reviewRepository.AddAsync(review);
    }

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        return await _reviewRepository.GetAverageRatingAsync(movieId);
    }
}