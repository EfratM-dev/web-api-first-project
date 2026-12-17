using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.ServiceTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class ProductsServiceTests
    {
        private static readonly int?[] NoCategories = [];

        private readonly TestFixture _fixture;
        private readonly Mock<IProductsRepository> _mockProductsRepository;
        private readonly ProductsService _productsService;

        public ProductsServiceTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockProductsRepository = fixture.CreateMockProductsRepository();
            _productsService = new ProductsService(_mockProductsRepository.Object);
        }

        // Get

        [Fact]
        public async Task Get_NoFilters_ReturnsProductsFromRepository()
        {
            // Act
            var result = await _productsService.Get(null, null, null, null, NoCategories);

            // Assert
            Assert.Equal(_fixture.Products, result);
        }

        [Fact]
        public async Task Get_AllFilters_PassesEachFilterToTheMatchingRepositoryParameter()
        {
            // Arrange: different min and max values, so swapping them would fail the Verify.
            int?[] categoryIds = [_fixture.Dairy.Id, _fixture.Bakery.Id];

            // Act
            await _productsService.Get("Chocolate", minPrice: 10, maxPrice: 30, "sweet", categoryIds);

            // Assert
            _mockProductsRepository.Verify(
                repository => repository.Get("Chocolate", 10, 30, "sweet", categoryIds),
                Times.Once);
        }

        [Fact]
        public async Task Get_NoMatchingProducts_ReturnsEmpty()
        {
            // Arrange
            _mockProductsRepository
                .Setup(repository => repository.Get("Pizza", null, null, null, NoCategories))
                .ReturnsAsync([]);

            // Act
            var result = await _productsService.Get("Pizza", null, null, null, NoCategories);

            // Assert
            Assert.Empty(result);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsProduct()
        {
            // Act
            var result = await _productsService.GetById(_fixture.Cheese.Id);

            // Assert
            Assert.Same(_fixture.Cheese, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _productsService.GetById(TestFixture.NonExistingId);

            // Assert
            Assert.Null(result);
        }
    }
}
