using Entities;
using Repository;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(SqlServerCollection.Name)]
    [Trait("Category", "Integration")]
    public class CategoriesRepositoryIntegrationTests : SqlServerIntegrationTest
    {
        private readonly CategoriesRepository _repository;

        public CategoriesRepositoryIntegrationTests(SqlServerDatabaseFixture database) : base(database)
        {
            _repository = new CategoriesRepository(Context);
        }

        [Fact]
        public async Task Get_ReturnsCategoriesSavedInDatabase()
        {
            Context.Categories.AddRange(TestData.Category("swimming"), TestData.Category("running"));
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();

            IEnumerable<Category> result = await _repository.Get();

            Assert.Equal(["running", "swimming"], result.Select(c => c.CategoryName).Order());
            Assert.All(result, category => Assert.True(category.Id > 0));
        }
    }
}
