using Entities;
using Repository;

namespace WebApi.Tests.RepositoryTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class ProductsRepositoryUnitTests
    {
        private static readonly int?[] NoCategories = [];

        private readonly TestFixture _fixture;
        private readonly ProductsRepository _productsRepository;

        public ProductsRepositoryUnitTests(TestFixture fixture)
        {
            _fixture = fixture;
            _productsRepository = new ProductsRepository(fixture.CreateMockContext().Object);
        }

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
                _fixture.Milk, _fixture.Bread, _fixture.ChocolateMilk, _fixture.Cheese, _fixture.ChocolateCake);
        }

        // Get - name

        [Fact]
        public async Task Get_ByName_ReturnsProductsWhoseNameContainsIt()
        {
            // Act
            var result = await GetAsync(name: "Chocolate");

            // Assert
            AssertProductsInOrder(result, _fixture.ChocolateMilk, _fixture.ChocolateCake);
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
            AssertProductsInOrder(result, _fixture.Milk, _fixture.Bread);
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
            AssertProductsInOrder(result, _fixture.ChocolateMilk, _fixture.Cheese, _fixture.ChocolateCake);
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
            AssertProductsInOrder(result, _fixture.Milk, _fixture.Bread);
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
            var result = await GetAsync(categoryIds: [_fixture.Bakery.Id]);

            // Assert
            AssertProductsInOrder(result, _fixture.Bread, _fixture.ChocolateCake);
        }

        [Fact]
        public async Task Get_ByMultipleCategories_ReturnsProductsOfAllOfThem()
        {
            // Act
            var result = await GetAsync(categoryIds: [_fixture.Dairy.Id, _fixture.Bakery.Id]);

            // Assert
            AssertProductsInOrder(result,
                _fixture.Milk, _fixture.Bread, _fixture.ChocolateMilk, _fixture.Cheese, _fixture.ChocolateCake);
        }

        [Fact]
        public async Task Get_ByNonExistingCategory_ReturnsEmpty()
        {
            // Act
            var result = await GetAsync(categoryIds: [TestFixture.NonExistingId]);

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
                categoryIds: [_fixture.Dairy.Id]);

            // Assert
            AssertProductsInOrder(result, _fixture.ChocolateMilk);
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
                categoryIds: [_fixture.Bakery.Id]);

            // Assert
            Assert.Empty(result);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsProduct()
        {
            // Act
            var result = await _productsRepository.GetById(_fixture.Cheese.Id);

            // Assert
            Assert.Same(_fixture.Cheese, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _productsRepository.GetById(TestFixture.NonExistingId);

            // Assert
            Assert.Null(result);
        }
    }
}
