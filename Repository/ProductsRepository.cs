using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class ProductsRepository : IProductsRepository
    {
        storeDBContext dbContext;
        public ProductsRepository(storeDBContext storeDBContext)
        {
                this.dbContext = storeDBContext;
        }
        public async Task<IEnumerable<Product>> Get(string? name, int? minPrice, int? maxPrice, string? description ,int?[] categoryIds)
        {
             return await dbContext.Products.Where(product =>
             (description == null ? (true) : (product.Description.Contains(description)))
             && (name == null ? (true) : (product.ProductName.Contains(name)))
             && ((minPrice == null) ? (true) : (product.Price >= minPrice))
             && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
             && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId))))
             .OrderBy(product => product.Price).Include(p => p.Category).ToListAsync();

            //List<Product> products = await query.Skip((position - 1) * skip)
            //.Take(skip).Include(product => product.Category).ToListAsync();
            //var total = await query.CountAsync();
            //       (products, total);

        }

        public async Task<Product> GetById(int id)
        {
            return await dbContext.Products
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id);
        }
    }
}
