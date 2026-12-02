using Microsoft.EntityFrameworkCore;
using Entities;

namespace Repository
{
    public class OrdersRepository : IOrdersRepository
    {
        storeDBContext context;
        IProductsRepository productsRepository;
        public OrdersRepository(storeDBContext context, IProductsRepository productsRepository)
        {
            this.context = context;
            this.productsRepository = productsRepository;
        }
        public async Task<Order> GetById(int id)
        {
            return await context.Orders.FindAsync(id);
        }
        public async Task<Order> Post(Order order)
        {
            await context.Orders.AddAsync(order);
            await context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).FirstOrDefaultAsync();
            await context.SaveChangesAsync();
            return order;
        }
    }
}
