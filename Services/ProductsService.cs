using Entities;
using Repository;

namespace Services
{
    public class ProductsService : IProductsService
    {
        IProductsRepository productsRepository;

        public ProductsService(IProductsRepository productsRepository)
        {
            this.productsRepository = productsRepository;
        }
        public async Task<IEnumerable<Product>> Get(string? name, int? maxPrice, int? minPrice, string? desc, int?[] categoryIds)
        {
            return await productsRepository.Get(name, maxPrice, minPrice, desc, categoryIds);
        }

        public async Task<Product> GetById(int id)
        {
            return await productsRepository.GetById(id);
        }
    }
}
