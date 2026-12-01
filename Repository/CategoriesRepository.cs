using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class CategoriesRepository : ICategoriesRepository
    {
        storeDBContext storeDBContext;

        public CategoriesRepository(storeDBContext storeDBContext)
        {
            this.storeDBContext = storeDBContext;
        }
        public async Task<IEnumerable<Category>> Get()
        {

            return await storeDBContext.Categories.ToListAsync();
        }
    }
}
