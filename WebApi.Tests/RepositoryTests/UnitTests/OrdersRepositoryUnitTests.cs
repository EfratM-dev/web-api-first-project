using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.RepositoryTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class OrdersRepositoryUnitTests
    {
        private readonly TestFixture _fixture;
        private readonly Mock<storeDBContext> _mockContext;
        private readonly OrdersRepository _ordersRepository;

        public OrdersRepositoryUnitTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockContext = fixture.CreateMockContext();
            _ordersRepository = new OrdersRepository(_mockContext.Object, new Mock<IProductsRepository>().Object);
        }

        private Mock<DbSet<Order>> MockOrders => Mock.Get(_mockContext.Object.Orders);

        // A fake DbSet does not really store what AddAsync gets, so the order is put in the fake list up front:
        // Post reloads the order after saving, and the reload has to find it.
        private Order CreateOrderToPost()
        {
            var newOrder = TestFixture.CreateOrder(id: 3, _fixture.Sara, (_fixture.ChocolateCake, 1));
            _mockContext.Setup(context => context.Orders).ReturnsDbSet(_fixture.Orders.Append(newOrder).ToList());
            return newOrder;
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsOrderWithItsItemsAndProducts()
        {
            // Act
            var result = await _ordersRepository.GetById(_fixture.MiriamOrder.Id);

            // Assert
            Assert.Same(_fixture.MiriamOrder, result);
            Assert.Equal(
                [(_fixture.Milk.Id, 2), (_fixture.Bread.Id, 1)],
                result.OrderItems.Select(item => (item.Product.Id, item.Quantity)));
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _ordersRepository.GetById(TestFixture.NonExistingId);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidOrder_AddsSavesAndReturnsOrder()
        {
            // Arrange
            var newOrder = CreateOrderToPost();

            // Act
            var result = await _ordersRepository.Post(newOrder);

            // Assert
            Assert.Same(newOrder, result);
            MockOrders.Verify(orders => orders.AddAsync(newOrder, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Post_SaveFails_ThrowsDbUpdateException()
        {
            // Arrange
            var newOrder = CreateOrderToPost();
            _mockContext
                .Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ordersRepository.Post(newOrder));
        }
    }
}
