using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class ProductsServiceTests
    {
        private readonly Mock<IProductsRepository> _productsRepositoryMock = new();
        private readonly ProductsService _service;

        public ProductsServiceTests()
        {
            _service = new ProductsService(_productsRepositoryMock.Object);
        }

        // ---------- Get (search) ----------

        public static TheoryData<string?, int?, int?, string?, int?[]> Filters => new()
        {
            { null, null, null, null, [] },
            { "shoes", null, null, null, [] },
            { null, 200, 50, null, [] },
            { null, null, null, "sport", [1, 2] }
        };

        [Theory]
        [MemberData(nameof(Filters))]
        public async Task Get_WithFilters_PassesFiltersToRepository(
            string? name, int? maxPrice, int? minPrice, string? description, int?[] categoryIds)
        {
            _productsRepositoryMock
                .Setup(r => r.Get(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync([]);

            await _service.Get(name, maxPrice, minPrice, description, categoryIds);

            _productsRepositoryMock.Verify(r => r.Get(name, maxPrice, minPrice, description, categoryIds), Times.Once);
        }

        [Fact]
        public async Task Get_ReturnsProductsFromRepository()
        {
            List<Product> products = [CreateProduct(id: 1), CreateProduct(id: 2)];
            _productsRepositoryMock.Setup(r => r.Get(null, null, null, null, It.IsAny<int?[]>())).ReturnsAsync(products);

            IEnumerable<Product> result = await _service.Get(null, null, null, null, []);

            Assert.Same(products, result);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_ProductFound_ReturnsProduct()
        {
            Product product = CreateProduct(id: 3);
            _productsRepositoryMock.Setup(r => r.GetById(3)).ReturnsAsync(product);

            Product result = await _service.GetById(3);

            Assert.Same(product, result);
        }

        [Fact]
        public async Task GetById_ProductNotFound_ReturnsNull()
        {
            _productsRepositoryMock.Setup(r => r.GetById(99)).ReturnsAsync((Product)null!);

            Product result = await _service.GetById(99);

            Assert.Null(result);
        }

        // ---------- Test data ----------

        private static Product CreateProduct(int id) =>
            new() { Id = id, ProductName = "snorkel", CategoryId = 1, Price = 52m, Description = "diving snorkel", ImageName = "snorkel.png" };
    }
}
