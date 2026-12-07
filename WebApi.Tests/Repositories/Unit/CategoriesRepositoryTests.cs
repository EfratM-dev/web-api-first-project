using Entities;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class CategoriesRepositoryTests : IDisposable
    {
        private readonly storeDBContext _context = InMemoryContextFactory.Create();
        private readonly CategoriesRepository _repository;

        public CategoriesRepositoryTests()
        {
            _repository = new CategoriesRepository(_context);
        }

        [Fact]
        public async Task Get_ReturnsAllCategories()
        {
            _context.Categories.AddRange(TestData.Category("swimming"), TestData.Category("running"));
            await _context.SaveChangesAsync();

            IEnumerable<Category> result = await _repository.Get();

            Assert.Equal(["swimming", "running"], result.Select(c => c.CategoryName).OrderByDescending(n => n));
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            IEnumerable<Category> result = await _repository.Get();

            Assert.Empty(result);
        }

        public void Dispose() => _context.Dispose();
    }
}
