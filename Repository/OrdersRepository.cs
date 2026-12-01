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
            Order order = await context.Orders.FindAsync(id);
            foreach (OrderItem oi in order.OrderItems)
            {
                oi.Product = await productsRepository.GetById(oi.ProductId);
            }
            //context.Orders.Include(order => order.OrderItems).ThenInclude(orderItem => orderItem.Product);
            return order;
        }
        public async Task<Order> Post(Order order)
        {
            await context.Orders.AddAsync(order);
            await context.SaveChangesAsync();
            return order;
        }
    }
}
