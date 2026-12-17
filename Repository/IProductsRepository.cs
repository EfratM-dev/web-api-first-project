using Entities;

namespace Repository
{
    public interface IProductsRepository
    {
        Task<IEnumerable<Product>> Get(string? name, int? minPrice, int? maxPrice, string? desc, int?[] categoryIds);

        Task<Product> GetById(int id);
    }
}