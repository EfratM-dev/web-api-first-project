using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.ServiceTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class OrdersServiceTests
    {
        private readonly TestFixture _fixture;
        private readonly Mock<IOrdersRepository> _mockOrdersRepository;
        private readonly OrdersService _ordersService;

        public OrdersServiceTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockOrdersRepository = fixture.CreateMockOrdersRepository();
            _ordersService = new OrdersService(
                _mockOrdersRepository.Object,
                fixture.CreateMockProductsRepository().Object,
                NullLogger<OrdersService>.Instance);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsOrder()
        {
            // Act
            var result = await _ordersService.GetById(_fixture.MiriamOrder.Id);

            // Assert
            Assert.Same(_fixture.MiriamOrder, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _ordersService.GetById(TestFixture.NonExistingId);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidOrder_SavesAndReturnsOrder()
        {
            // Arrange
            var newOrder = TestFixture.CreateOrder(id: 0, _fixture.Sara, (_fixture.ChocolateCake, 1));

            // Act
            var result = await _ordersService.Post(newOrder);

            // Assert
            Assert.Same(newOrder, result);
            _mockOrdersRepository.Verify(repository => repository.Post(newOrder), Times.Once);
        }

        [Fact]
        public async Task Post_RepositoryFails_ThrowsDbUpdateException()
        {
            // Arrange: e.g. the database rejects an order whose product does not exist.
            var newOrder = TestFixture.CreateOrder(id: 0, _fixture.Sara, (_fixture.ChocolateCake, 1));
            _mockOrdersRepository
                .Setup(repository => repository.Post(newOrder))
                .ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _ordersService.Post(newOrder));
        }

        // ValidateOrderSum

        [Fact]
        public async Task ValidateOrderSum_SumMatchesProductPrices_DoesNotThrow()
        {
            // Arrange: 2 x Milk (6) + 1 x Bread (12) = 24, the sum CreateOrder sets.
            var order = TestFixture.CreateOrder(id: 0, _fixture.Miriam, (_fixture.Milk, 2), (_fixture.Bread, 1));

            // Act
            var exception = await Record.ExceptionAsync(() => _ordersService.ValidateOrderSum(order));

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public async Task ValidateOrderSum_SumDoesNotMatchProductPrices_Throws()
        {
            // Arrange: the client sent a lower sum than the prices on the server add up to.
            var order = TestFixture.CreateOrder(id: 0, _fixture.Miriam, (_fixture.Milk, 2), (_fixture.Bread, 1));
            order.OrderSum = 1;

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _ordersService.ValidateOrderSum(order));
            Assert.Equal("The order sum does not match to the data. try ordering again.", exception.Message);
        }
    }
}
