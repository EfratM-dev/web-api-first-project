using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductsService> _productsServiceMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _controller = new ProductsController(_productsServiceMock.Object, _mapperMock.Object);
        }

        // ---------- GET api/Products?filters ----------

        public static TheoryData<string?, int?, int?, string?, int?[]> Filters => new()
        {
            { null, null, null, null, [] },
            { "shoes", null, null, null, [] },
            { null, 200, 50, null, [] },
            { null, null, null, "sport", [1, 2] }
        };

        [Theory]
        [MemberData(nameof(Filters))]
        public async Task Get_WithFilters_PassesFiltersToService(
            string? name, int? maxPrice, int? minPrice, string? description, int?[] categoryIds)
        {
            _productsServiceMock
                .Setup(s => s.Get(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync([]);

            await _controller.Get(name, maxPrice, minPrice, description, categoryIds);

            _productsServiceMock.Verify(s => s.Get(name, maxPrice, minPrice, description, categoryIds), Times.Once);
        }

        [Fact]
        public async Task Get_ServiceReturnsProducts_ReturnsOkWithMappedProducts()
        {
            List<Product> products = [CreateProduct(id: 1), CreateProduct(id: 2)];
            List<ProductDTO> expectedDtos = [CreateProductDto(id: 1), CreateProductDto(id: 2)];
            _productsServiceMock
                .Setup(s => s.Get(null, null, null, null, It.IsAny<int?[]>()))
                .ReturnsAsync(products);
            _mapperMock.Setup(m => m.Map<IEnumerable<ProductDTO>>(products)).Returns(expectedDtos);

            ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get(null, null, null, null, []);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(expectedDtos, ok.Value);
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNoContent()
        {
            _productsServiceMock
                .Setup(s => s.Get(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync((IEnumerable<Product>)null!);

            ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get(null, null, null, null, []);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- GET api/Products/{id} ----------

        [Fact]
        public async Task GetById_ProductFound_ReturnsOkWithMappedProduct()
        {
            Product product = CreateProduct(id: 3);
            ProductDTO expectedDto = CreateProductDto(id: 3);
            _productsServiceMock.Setup(s => s.GetById(3)).ReturnsAsync(product);
            _mapperMock.Setup(m => m.Map<ProductDTO>(product)).Returns(expectedDto);

            ActionResult<ProductDTO> result = await _controller.Get(3);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(expectedDto, ok.Value);
        }

        [Fact]
        public async Task GetById_ProductNotFound_ReturnsNoContent()
        {
            _productsServiceMock.Setup(s => s.GetById(99)).ReturnsAsync((Product)null!);

            ActionResult<ProductDTO> result = await _controller.Get(99);

            Assert.IsType<NoContentResult>(result.Result);
        }

        // ---------- Test data ----------

        private static Product CreateProduct(int id) =>
            new() { Id = id, ProductName = "snorkel", CategoryId = 1, Price = 52m, Description = "diving snorkel", ImageName = "snorkel.png" };

        private static ProductDTO CreateProductDto(int id) =>
            new(id, "snorkel", "swimming", 52m);
    }
}
