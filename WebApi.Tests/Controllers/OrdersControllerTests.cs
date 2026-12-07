using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrdersService> _ordersServiceMock = new();
        private readonly Mock<IProductsService> _productsServiceMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _controller = new OrdersController(_ordersServiceMock.Object, _productsServiceMock.Object, _mapperMock.Object);
        }

        // ---------- GET api/Orders/{id} ----------

        [Fact]
        public async Task Get_OrderFound_ReturnsOkWithMappedOrder()
        {
            Order order = CreateOrder(id: 18);
            ToOrderDTO expectedDto = CreateToOrderDto(id: 18);
            _ordersServiceMock.Setup(s => s.GetById(18)).ReturnsAsync(order);
            _mapperMock.Setup(m => m.Map<ToOrderDTO>(order)).Returns(expectedDto);

            ActionResult<ToOrderDTO> result = await _controller.Get(18);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(expectedDto, ok.Value);
        }

        [Fact]
        public async Task Get_OrderNotFound_ReturnsNoContent()
        {
            _ordersServiceMock.Setup(s => s.GetById(99)).ReturnsAsync((Order)null!);

            ActionResult<ToOrderDTO> result = await _controller.Get(99);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- POST api/Orders ----------

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtGetWithNewId()
        {
            FromOrderDTO orderDto = CreateFromOrderDto();
            Order mappedOrder = CreateOrder(id: 0);
            Order savedOrder = CreateOrder(id: 18);
            ToOrderDTO expectedDto = CreateToOrderDto(id: 18);
            _mapperMock.Setup(m => m.Map<Order>(orderDto)).Returns(mappedOrder);
            _ordersServiceMock.Setup(s => s.Post(mappedOrder)).ReturnsAsync(savedOrder);
            _mapperMock.Setup(m => m.Map<ToOrderDTO>(savedOrder)).Returns(expectedDto);

            ActionResult<ToOrderDTO> result = await _controller.Post(orderDto);

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), created.ActionName);
            Assert.Equal(18, created.RouteValues!["id"]);
            Assert.Same(expectedDto, created.Value);
        }

        [Fact]
        public async Task Post_ValidOrder_SendsMappedOrderToService()
        {
            FromOrderDTO orderDto = CreateFromOrderDto();
            Order mappedOrder = CreateOrder(id: 0);
            _mapperMock.Setup(m => m.Map<Order>(orderDto)).Returns(mappedOrder);
            _ordersServiceMock.Setup(s => s.Post(mappedOrder)).ReturnsAsync(CreateOrder(id: 18));

            await _controller.Post(orderDto);

            _ordersServiceMock.Verify(s => s.Post(mappedOrder), Times.Once);
        }

        // ---------- Test data ----------

        private static FromOrderDTO CreateFromOrderDto() =>
            new(new DateOnly(2026, 12, 5), 173.90m, 1,
            [
                new FromOrderItemDTO(1, 1),
                new FromOrderItemDTO(6, 2)
            ]);

        private static Order CreateOrder(int id) =>
            new() { Id = id, Date = new DateOnly(2026, 12, 5), OrderSum = 173.90m, UserId = 1 };

        private static ToOrderDTO CreateToOrderDto(int id) =>
            new(id, new DateOnly(2026, 12, 5), 173.90m, 1,
            [
                new ToOrderItemDTO("snorkel", 1, 52m),
                new ToOrderItemDTO("swim_goggles", 2, 36m)
            ]);
    }
}
