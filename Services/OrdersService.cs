using Entities;
using Repository;

namespace Services
{
    public class OrdersService : IOrdersService
    {
        IOrdersRepository ordersRepository;
        public OrdersService(IOrdersRepository ordersRepository)
        {
            this.ordersRepository = ordersRepository;
        }

        public async Task<Order> GetById(int id)
        {
            return await ordersRepository.GetById(id);
        }

        public async Task<Order> Post(Order order)
        {
            return await ordersRepository.Post(order);
        }
    }
}
