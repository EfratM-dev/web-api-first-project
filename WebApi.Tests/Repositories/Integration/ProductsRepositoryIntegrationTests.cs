using Entities;
using Repository;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(SqlServerCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProductsRepositoryIntegrationTests : SqlServerIntegrationTest
    {
        private readonly ProductsRepository _repository;
        private readonly Category _swimming = TestData.Category("swimming");
        private readonly Category _running = TestData.Category("running");

        public ProductsRepositoryIntegrationTests(SqlServerDatabaseFixture database) : base(database)
        {
            _repository = new ProductsRepository(Context);
            Context.Products.AddRange(
                TestData.Product(_swimming, "snorkel", 52m, "diving snorkel"),
                TestData.Product(_swimming, "swim_cap", 15m, "silicone cap"),
                TestData.Product(_running, "running_shoes", 420m, "light shoes"),
                TestData.Product(_running, "sports_socks", 30m, "cotton socks"));
            Context.SaveChanges();
            Context.ChangeTracker.Clear();
        }

        [Fact]
        public async Task Get_NoFilters_ReturnsAllOrderedByPriceWithCategory()
        {
            IEnumerable<Product> result = await _repository.Get(null, null, null, null, []);

            Assert.Equal(["swim_cap", "sports_socks", "snorkel", "running_shoes"], result.Select(p => p.ProductName));
            Assert.All(result, product => Assert.NotNull(product.Category));
        }

        [Fact]
        public async Task Get_FilterByNameAndDescription_TranslatesContainsToSql()
        {
            Assert.Equal("snorkel", Assert.Single(await _repository.Get("snork", null, null, null, [])).ProductName);
            Assert.Equal("sports_socks", Assert.Single(await _repository.Get(null, null, null, "cotton", [])).ProductName);
        }

        [Fact]
        public async Task Get_FilterByPriceRange_ReturnsProductsInRange()
        {
            IEnumerable<Product> result = await _repository.Get(null, 100, 20, null, []);

            Assert.Equal(["sports_socks", "snorkel"], result.Select(p => p.ProductName));
        }

        [Fact]
        public async Task Get_FilterByCategoryIds_ReturnsOnlyThoseCategories()
        {
            IEnumerable<Product> result = await _repository.Get(null, null, null, null, [_running.Id]);

            Assert.Equal(["sports_socks", "running_shoes"], result.Select(p => p.ProductName));
        }

        [Fact]
        public async Task GetById_ProductExists_ReturnsProduct()
        {
            int snorkelId = Context.Products.Single(p => p.ProductName == "snorkel").Id;

            Product result = await _repository.GetById(snorkelId);

            Assert.Equal(52m, result.Price);
        }

        [Fact]
        public async Task GetById_ProductDoesNotExist_ReturnsNull()
        {
            Product result = await _repository.GetById(int.MaxValue);

            Assert.Null(result);
        }
    }
}
