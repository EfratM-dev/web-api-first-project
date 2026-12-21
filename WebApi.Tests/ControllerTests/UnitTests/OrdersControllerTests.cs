using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.ControllerTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class OrdersControllerTests
    {
        private readonly TestFixture _fixture;
        private readonly Mock<IOrdersService> _mockOrdersService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly OrdersController _ordersController;

        public OrdersControllerTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockOrdersService = fixture.CreateMockOrdersService();
            _mockMapper = new Mock<IMapper>();
            _ordersController = new OrdersController(_mockOrdersService.Object, _mockMapper.Object);
        }

        private ToOrderDTO SetupMapToOrderDto(Order order)
        {
            var toOrderDto = TestFixture.ToOrderDto(order);
            _mockMapper.Setup(mapper => mapper.Map<ToOrderDTO>(order)).Returns(toOrderDto);
            return toOrderDto;
        }

        // Sets up the request body and its mapping to the order the service will get.
        private (FromOrderDTO FromOrderDto, Order Order) SetupNewOrderRequest()
        {
            var newOrder = TestFixture.CreateOrder(id: 3, _fixture.Sara, (_fixture.ChocolateCake, 1));
            var fromOrderDto = TestFixture.ToFromOrderDto(newOrder);
            _mockMapper.Setup(mapper => mapper.Map<Order>(fromOrderDto)).Returns(newOrder);
            return (fromOrderDto, newOrder);
        }

        // Get

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithOrder()
        {
            // Arrange
            var expectedDto = SetupMapToOrderDto(_fixture.MiriamOrder);

            // Act
            var result = await _ordersController.Get(_fixture.MiriamOrder.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedDto, okResult.Value);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNoContent()
        {
            // Act
            var result = await _ordersController.Get(TestFixture.NonExistingId);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Post

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtGetWithOrder()
        {
            // Arrange
            var (fromOrderDto, newOrder) = SetupNewOrderRequest();
            var expectedDto = SetupMapToOrderDto(newOrder);

            // Act
            var result = await _ordersController.Post(fromOrderDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), createdResult.ActionName);
            Assert.Equal(newOrder.Id, createdResult.RouteValues!["Id"]);
            Assert.Equal(expectedDto, createdResult.Value);
            _mockOrdersService.Verify(service => service.Post(newOrder), Times.Once);
        }

        [Fact]
        public async Task Post_ServiceFails_ReturnsBadRequestWithMessage()
        {
            // Arrange: e.g. the database rejects an order whose product does not exist.
            var (fromOrderDto, newOrder) = SetupNewOrderRequest();
            _mockOrdersService
                .Setup(service => service.Post(newOrder))
                .ThrowsAsync(new DbUpdateException("order could not be saved"));

            // Act
            var result = await _ordersController.Post(fromOrderDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("order could not be saved", badRequestResult.Value);
        }
    }
}
