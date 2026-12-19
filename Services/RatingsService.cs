using Entities;
using Repository;

namespace Services
{
    public class RatingsService : IRatingsService
    {
        IRatingsRepository _ratingsRepository;

        public RatingsService(IRatingsRepository ratingsRepository)
        {
            _ratingsRepository = ratingsRepository;
        }
        public async Task Insert(Rating rating)
        {
            await _ratingsRepository.Insert(rating);
        }
    }
}
