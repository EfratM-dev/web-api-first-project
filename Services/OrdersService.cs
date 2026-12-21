using Entities;
using Microsoft.Extensions.Logging;
using Repository;

namespace Services
{
    public class OrdersService : IOrdersService
    {
        IOrdersRepository ordersRepository;
        IProductsRepository productsRepository;
        ILogger<OrdersService> logger;
        public OrdersService(IOrdersRepository ordersRepository, IProductsRepository productsRepository, ILogger<OrdersService> logger)
        {
            this.ordersRepository = ordersRepository;
            this.productsRepository = productsRepository;
            this.logger = logger;
        }

        public async Task<Order> GetById(int id)
        {
            return await ordersRepository.GetById(id);
        }

        public async Task<Order> Post(Order order)
        {            
            return await ordersRepository.Post(order);
        }

        public async Task ValidateOrderSum(Order order)
        {
            decimal orderSum = 0;

            foreach (OrderItem orderItem in order.OrderItems)
            {
                orderSum += orderItem.Quantity * (await productsRepository.GetById(orderItem.ProductId)).Price;
            }
            if (order.OrderSum != orderSum)
            {
                logger.LogWarning("The order total received by the client does not match the amount calculated on the server.");
                throw new Exception("The order sum does not match to the data. try ordering again.");
            }
        }
    }
}
