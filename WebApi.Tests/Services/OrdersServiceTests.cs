using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class OrdersServiceTests
    {
        private readonly Mock<IOrdersRepository> _ordersRepositoryMock = new();
        private readonly OrdersService _service;

        public OrdersServiceTests()
        {
            _service = new OrdersService(_ordersRepositoryMock.Object);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_OrderFound_ReturnsOrder()
        {
            Order order = CreateOrder(id: 18);
            _ordersRepositoryMock.Setup(r => r.GetById(18)).ReturnsAsync(order);

            Order result = await _service.GetById(18);

            Assert.Same(order, result);
        }

        [Fact]
        public async Task GetById_OrderNotFound_ReturnsNull()
        {
            _ordersRepositoryMock.Setup(r => r.GetById(99)).ReturnsAsync((Order)null!);

            Order result = await _service.GetById(99);

            Assert.Null(result);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_SavesOrderAndReturnsSavedOrder()
        {
            Order newOrder = CreateOrder(id: 0);
            Order savedOrder = CreateOrder(id: 18);
            _ordersRepositoryMock.Setup(r => r.Post(newOrder)).ReturnsAsync(savedOrder);

            Order result = await _service.Post(newOrder);

            Assert.Same(savedOrder, result);
            _ordersRepositoryMock.Verify(r => r.Post(newOrder), Times.Once);
        }

        // ---------- Test data ----------

        private static Order CreateOrder(int id) =>
            new()
            {
                Id = id,
                Date = new DateOnly(2026, 12, 5),
                OrderSum = 173.90m,
                UserId = 1,
                OrderItems =
                [
                    new OrderItem { ProductId = 1, Quantity = 1 },
                    new OrderItem { ProductId = 6, Quantity = 2 }
                ]
            };
    }
}
