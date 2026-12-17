using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.ControllerTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class ProductsControllerTests
    {
        private static readonly int?[] NoCategories = [];

        private readonly TestFixture _fixture;
        private readonly Mock<IProductsService> _mockProductsService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ProductsController _productsController;

        public ProductsControllerTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockProductsService = fixture.CreateMockProductsService();
            _mockMapper = new Mock<IMapper>();
            _productsController = new ProductsController(_mockProductsService.Object, _mockMapper.Object);
        }

        private List<ProductDTO> SetupMapToProductDtos(IEnumerable<Product> products)
        {
            var productDtos = products.Select(TestFixture.ToProductDto).ToList();
            _mockMapper.Setup(mapper => mapper.Map<IEnumerable<ProductDTO>>(products)).Returns(productDtos);
            return productDtos;
        }

        // Get (list)

        [Fact]
        public async Task Get_NoFilters_ReturnsOkWithAllProducts()
        {
            // Arrange
            var expectedDtos = SetupMapToProductDtos(_fixture.Products);

            // Act
            var result = await _productsController.Get(null, null, null, null, NoCategories);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedDtos, okResult.Value);
        }

        [Fact]
        public async Task Get_AllFilters_PassesEachFilterToTheMatchingServiceParameter()
        {
            // Arrange: different min and max values, so swapping them would fail the Verify.
            int?[] categoryIds = [_fixture.Dairy.Id];

            // Act
            await _productsController.Get("Chocolate", minPrice: 10, maxPrice: 30, desc: "sweet", categoryIds);

            // Assert
            _mockProductsService.Verify(
                service => service.Get("Chocolate", 10, 30, "sweet", categoryIds),
                Times.Once);
        }

        [Fact]
        public async Task Get_NoMatchingProducts_ReturnsOkWithEmptyList()
        {
            // Arrange
            IEnumerable<Product> noProducts = [];
            _mockProductsService
                .Setup(service => service.Get("Pizza", null, null, null, NoCategories))
                .ReturnsAsync(noProducts);
            SetupMapToProductDtos(noProducts);

            // Act
            var result = await _productsController.Get("Pizza", null, null, null, NoCategories);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(okResult.Value));
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNoContent()
        {
            // Arrange
            _mockProductsService
                .Setup(service => service.Get(null, null, null, null, NoCategories))
                .ReturnsAsync((IEnumerable<Product>)null!);

            // Act
            var result = await _productsController.Get(null, null, null, null, NoCategories);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }

        // Get by id

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkWithProduct()
        {
            // Arrange
            var expectedDto = TestFixture.ToProductDto(_fixture.Cheese);
            _mockMapper.Setup(mapper => mapper.Map<ProductDTO>(_fixture.Cheese)).Returns(expectedDto);

            // Act
            var result = await _productsController.Get(_fixture.Cheese.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedDto, okResult.Value);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNoContent()
        {
            // Act
            var result = await _productsController.Get(TestFixture.NonExistingId);

            // Assert
            Assert.IsType<NoContentResult>(result.Result);
        }
    }
}
