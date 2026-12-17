using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repository;

namespace WebApi.Tests.RepositoryTests.IntegrationTests
{
    [Collection(TestCollection.Name)]
    [Trait("Category", "Integration")]
    public class OrdersRepositoryIntegrationTests : IAsyncLifetime
    {
        private readonly TestFixture _fixture;
        private storeDBContext _dbContext = null!;
        private OrdersRepository _ordersRepository = null!;
        private Catalog _catalog = null!;
        private User _buyer = null!;

        public OrdersRepositoryIntegrationTests(TestFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            _dbContext = await _fixture.CreateTestDbContextInTransactionAsync();
            _ordersRepository = new OrdersRepository(_dbContext, new Mock<IProductsRepository>().Object);
            _catalog = await TestFixture.SeedCatalogAsync(_dbContext);
            _buyer = await TestFixture.SeedUserAsync(_dbContext);
        }

        public async Task DisposeAsync() => await _dbContext.DisposeAsync();

        private async Task<Order> AddOrderToDatabaseAsync(params (Product Product, int Quantity)[] items)
        {
            var order = TestFixture.CreateOrderToSave(_buyer, items);
            await _dbContext.Orders.AddAsync(order);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();
            return order;
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsOrderWithItsItemsAndProducts()
        {
            // Arrange
            var order = await AddOrderToDatabaseAsync((_catalog.Milk, 2), (_catalog.Bread, 1));

            // Act
            var result = await _ordersRepository.GetById(order.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(24, result.OrderSum);
            Assert.All(result.OrderItems, item => Assert.NotNull(item.Product));
            Assert.Equal(
                [(_catalog.Milk.ProductName, 2), (_catalog.Bread.ProductName, 1)],
                result.OrderItems.OrderBy(item => item.Id).Select(item => (item.Product.ProductName, item.Quantity)));
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _ordersRepository.GetById(int.MaxValue);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidOrder_SavesOrderAndItemsAndDatabaseAssignsIds()
        {
            // Arrange
            var newOrder = TestFixture.CreateOrderToSave(_buyer, (_catalog.Milk, 2), (_catalog.Bread, 1));

            // Act
            var result = await _ordersRepository.Post(newOrder);

            // Assert
            Assert.NotEqual(0, result.Id);
            _dbContext.ChangeTracker.Clear();
            var savedOrder = await _dbContext.Orders.Include(order => order.OrderItems).SingleAsync(order => order.Id == result.Id);
            Assert.Equal(_buyer.Id, savedOrder.UserId);
            Assert.Equal(24, savedOrder.OrderSum);
            Assert.Equal(2, savedOrder.OrderItems.Count);
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsOrderWithItsProductsLoaded()
        {
            // Arrange: the order to save holds only product ids, so any product on the result was loaded by Post.
            var newOrder = TestFixture.CreateOrderToSave(_buyer, (_catalog.Cheese, 1));

            // Act
            var result = await _ordersRepository.Post(newOrder);

            // Assert
            var orderItem = Assert.Single(result.OrderItems);
            Assert.NotNull(orderItem.Product);
            Assert.Equal(_catalog.Cheese.ProductName, orderItem.Product.ProductName);
        }

        [Fact]
        public async Task Post_NonExistingUser_ThrowsDbUpdateException()
        {
            // Arrange
            var newOrder = TestFixture.CreateOrderToSave(_buyer, (_catalog.Milk, 1));
            newOrder.UserId = int.MaxValue;

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ordersRepository.Post(newOrder));
        }

        [Fact]
        public async Task Post_NonExistingProduct_ThrowsDbUpdateException()
        {
            // Arrange
            var newOrder = TestFixture.CreateOrderToSave(_buyer, (_catalog.Milk, 1));
            newOrder.OrderItems.Single().ProductId = int.MaxValue;

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ordersRepository.Post(newOrder));
        }
    }
}
