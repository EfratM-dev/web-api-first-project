using Entities;

namespace Repository
{
    public class RatingsRepository : IRatingsRepository
    {
        storeDBContext _storeDBContext;
        public RatingsRepository(storeDBContext storeDBContext)
        {
            _storeDBContext = storeDBContext;
        }
        public async Task Insert(Rating rating)
        {
            await _storeDBContext.AddAsync(rating);
            await _storeDBContext.SaveChangesAsync();
        }
    }
}
