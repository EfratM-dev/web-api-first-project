using Entities;
using Repository;

namespace WebApi.Tests.RepositoryTests.IntegrationTests
{
    [Collection(TestCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProductsRepositoryIntegrationTests : IAsyncLifetime
    {
        private static readonly int?[] NoCategories = [];

        private readonly TestFixture _fixture;
        private storeDBContext _dbContext = null!;
        private ProductsRepository _productsRepository = null!;
        private Catalog _catalog = null!;

        public ProductsRepositoryIntegrationTests(TestFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            _dbContext = await _fixture.CreateTestDbContextInTransactionAsync();
            _productsRepository = new ProductsRepository(_dbContext);
            _catalog = await TestFixture.SeedCatalogAsync(_dbContext);
        }

        public async Task DisposeAsync() => await _dbContext.DisposeAsync();

        private Task<IEnumerable<Product>> GetAsync(
            string? name = null, int? minPrice = null, int? maxPrice = null, string? description = null, int?[]? categoryIds = null) =>
            _productsRepository.Get(name, minPrice, maxPrice, description, categoryIds ?? NoCategories);

        // Checks both which products came back and that they are sorted by price.
        private static void AssertProductsInOrder(IEnumerable<Product> result, params Product[] expected) =>
            Assert.Equal(expected.Select(product => product.Id), result.Select(product => product.Id));

        // Get - no filters

        [Fact]
        public async Task Get_NoFilters_ReturnsAllProductsOrderedByPrice()
        {
            // Act
            var result = await GetAsync();

            // Assert
            AssertProductsInOrder(result,
                _catalog.Milk, _catalog.Bread, _catalog.ChocolateMilk, _catalog.Cheese, _catalog.ChocolateCake);
        }

        [Fact]
        public async Task Get_NoFilters_LoadsEachProductsCategory()
        {
            // Act
            var result = await GetAsync();

            // Assert
            Assert.All(result, product => Assert.NotNull(product.Category));
            Assert.Equal(_catalog.Dairy.CategoryName, result.Single(product => product.Id == _catalog.Milk.Id).Category.CategoryName);
        }

        // Get - name

        [Fact]
        public async Task Get_ByName_ReturnsProductsWhoseNameContainsIt()
        {
            // Act
            var result = await GetAsync(name: "Chocolate");

            // Assert
            AssertProductsInOrder(result, _catalog.ChocolateMilk, _catalog.ChocolateCake);
        }

        [Fact]
        public async Task Get_ByNameInDifferentCase_IgnoresCase()
        {
            // Act: SQL Server's default collation compares text without case.
            var result = await GetAsync(name: "chocolate");

            // Assert
            AssertProductsInOrder(result, _catalog.ChocolateMilk, _catalog.ChocolateCake);
        }

        [Fact]
        public async Task Get_ByNameWithNoMatch_ReturnsEmpty()
        {
            // Act
            var result = await GetAsync(name: "Pizza");

            // Assert
            Assert.Empty(result);
        }

        // Get - description

        [Fact]
        public async Task Get_ByDescription_ReturnsProductsWhoseDescriptionContainsIt()
        {
            // Act
            var result = await GetAsync(description: "fresh");

            // Assert
            AssertProductsInOrder(result, _catalog.Milk, _catalog.Bread);
        }

        [Fact]
        public async Task Get_ByDescriptionWithNoMatch_ReturnsEmpty()
        {
            // Act
            var result = await GetAsync(description: "salty");

            // Assert
            Assert.Empty(result);
        }

        // Get - minimum price

        [Fact]
        public async Task Get_ByMinPrice_ReturnsProductsFromThatPriceIncluded()
        {
            // Act
            var result = await GetAsync(minPrice: 15);

            // Assert
            AssertProductsInOrder(result, _catalog.ChocolateMilk, _catalog.Cheese, _catalog.ChocolateCake);
        }

        [Fact]
        public async Task Get_ByMinPriceAboveAllProducts_ReturnsEmpty()
        {
            // Act
            var result = await GetAsync(minPrice: 100);

            // Assert
            Assert.Empty(result);
        }

        // Get - maximum price

        [Fact]
        public async Task Get_ByMaxPrice_ReturnsProductsUpToThatPriceIncluded()
        {
            // Act
            var result = await GetAsync(maxPrice: 12);

            // Assert
            AssertProductsInOrder(result, _catalog.Milk, _catalog.Bread);
        }

        [Fact]
        public async Task Get_ByMaxPriceBelowAllProducts_ReturnsEmpty()
        {
            // Act
            var result = await GetAsync(maxPrice: 1);

            // Assert
            Assert.Empty(result);
        }

        // Get - categories

        [Fact]
        public async Task Get_ByOneCategory_ReturnsOnlyThatCategory()
        {
            // Act
            var result = await GetAsync(categoryIds: [_catalog.Bakery.Id]);

            // Assert
            AssertProductsInOrder(result, _catalog.Bread, _catalog.ChocolateCake);
        }

        [Fact]
        public async Task Get_ByMultipleCategories_ReturnsProductsOfAllOfThem()
        {
            // Act
            var result = await GetAsync(categoryIds: [_catalog.Dairy.Id, _catalog.Bakery.Id]);

            // Assert
            AssertProductsInOrder(result,
                _catalog.Milk, _catalog.Bread, _catalog.ChocolateMilk, _catalog.Cheese, _catalog.ChocolateCake);
        }

        [Fact]
        public async Task Get_ByNonExistingCategory_ReturnsEmpty()
        {
            // Act
            var result = await GetAsync(categoryIds: [int.MaxValue]);

            // Assert
            Assert.Empty(result);
        }

        // Get - all filters together

        [Fact]
        public async Task Get_AllFiltersTogether_ReturnsOnlyProductsMatchingEveryFilter()
        {
            // Act: every filter on its own would keep more products; together only Chocolate Milk matches all of them.
            var result = await GetAsync(
                name: "Chocolate",
                description: "sweet",
                minPrice: 10,
                maxPrice: 30,
                categoryIds: [_catalog.Dairy.Id]);

            // Assert
            AssertProductsInOrder(result, _catalog.ChocolateMilk);
        }

        [Fact]
        public async Task Get_AllFiltersTogetherWithNoProductMatchingAll_ReturnsEmpty()
        {
            // Act: Chocolate Cake matches name, description and category, but its price (40) is above the maximum.
            var result = await GetAsync(
                name: "Chocolate",
                description: "sweet",
                minPrice: 10,
                maxPrice: 30,
                categoryIds: [_catalog.Bakery.Id]);

            // Assert
            Assert.Empty(result);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsProductWithItsCategory()
        {
            // Act
            var result = await _productsRepository.GetById(_catalog.Cheese.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_catalog.Cheese.ProductName, result.ProductName);
            Assert.NotNull(result.Category);
            Assert.Equal(_catalog.Dairy.CategoryName, result.Category.CategoryName);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _productsRepository.GetById(int.MaxValue);

            // Assert
            Assert.Null(result);
        }
    }
}
