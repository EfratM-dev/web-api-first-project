using Entities;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class ProductsRepositoryTests : IDisposable
    {
        private readonly storeDBContext _context = InMemoryContextFactory.Create();
        private readonly ProductsRepository _repository;
        private readonly Category _swimming = TestData.Category("swimming");
        private readonly Category _running = TestData.Category("running");

        public ProductsRepositoryTests()
        {
            _repository = new ProductsRepository(_context);
            _context.Products.AddRange(
                TestData.Product(_swimming, "snorkel", 52m, "diving snorkel"),
                TestData.Product(_swimming, "swim_cap", 15m, "silicone cap"),
                TestData.Product(_running, "running_shoes", 420m, "light shoes"),
                TestData.Product(_running, "sports_socks", 30m, "cotton socks"));
            _context.SaveChanges();
        }

        // ---------- Get (search) ----------

        [Fact]
        public async Task Get_NoFilters_ReturnsAllProductsOrderedByPrice()
        {
            IEnumerable<Product> result = await _repository.Get(null, null, null, null, []);

            Assert.Equal(["swim_cap", "sports_socks", "snorkel", "running_shoes"], result.Select(p => p.ProductName));
        }

        [Fact]
        public async Task Get_NoFilters_LoadsCategory()
        {
            IEnumerable<Product> result = await _repository.Get(null, null, null, null, []);

            Assert.All(result, product => Assert.NotNull(product.Category));
        }

        [Fact]
        public async Task Get_FilterByName_ReturnsProductsWhoseNameContainsText()
        {
            IEnumerable<Product> result = await _repository.Get("s", null, null, null, []);

            Assert.Equal(["swim_cap", "sports_socks", "snorkel", "running_shoes"], result.Select(p => p.ProductName));
            Assert.Single(await _repository.Get("snork", null, null, null, []));
        }

        [Fact]
        public async Task Get_FilterByDescription_ReturnsMatchingProducts()
        {
            IEnumerable<Product> result = await _repository.Get(null, null, null, "socks", []);

            Assert.Equal("sports_socks", Assert.Single(result).ProductName);
        }

        [Theory]
        [InlineData(null, 50, new[] { "swim_cap", "sports_socks" })]
        [InlineData(50, null, new[] { "snorkel", "running_shoes" })]
        [InlineData(20, 100, new[] { "sports_socks", "snorkel" })]
        public async Task Get_FilterByPriceRange_ReturnsProductsInRange(int? minPrice, int? maxPrice, string[] expectedNames)
        {
            IEnumerable<Product> result = await _repository.Get(null, maxPrice, minPrice, null, []);

            Assert.Equal(expectedNames, result.Select(p => p.ProductName));
        }

        [Fact]
        public async Task Get_FilterByCategoryIds_ReturnsOnlyThoseCategories()
        {
            IEnumerable<Product> result = await _repository.Get(null, null, null, null, [_running.Id]);

            Assert.All(result, product => Assert.Equal(_running.Id, product.CategoryId));
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task Get_CombinedFilters_ReturnsProductsMatchingAll()
        {
            IEnumerable<Product> result = await _repository.Get("s", 100, 20, null, [_swimming.Id]);

            Assert.Equal("snorkel", Assert.Single(result).ProductName);
        }

        [Fact]
        public async Task Get_NothingMatches_ReturnsEmptyList()
        {
            IEnumerable<Product> result = await _repository.Get("bicycle", null, null, null, []);

            Assert.Empty(result);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_ProductExists_ReturnsProduct()
        {
            Product snorkel = _context.Products.Single(p => p.ProductName == "snorkel");

            Product result = await _repository.GetById(snorkel.Id);

            Assert.Equal("snorkel", result.ProductName);
        }

        [Fact]
        public async Task GetById_ProductDoesNotExist_ReturnsNull()
        {
            Product result = await _repository.GetById(9999);

            Assert.Null(result);
        }

        public void Dispose() => _context.Dispose();
    }
}
