using Entities;
using Repository;

namespace Services
{
    public class CategoriesService : ICategoriesService
    {
        ICategoriesRepository categoriesRepository;

        public CategoriesService(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }
        public async Task<IEnumerable<Category>> Get()
        {
            return await categoriesRepository.Get();
        }

    }
}
