using Entities;

namespace Services
{
    public interface IProductsService
    {
        Task<IEnumerable<Product>> Get(string? name, int? minPrice, int? maxPrice, string? desc, int?[] categoryIds);
        Task<Product> GetById(int id);
    }
}