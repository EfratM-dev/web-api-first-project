using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class CategoriesServiceTests
    {
        private readonly Mock<ICategoriesRepository> _categoriesRepositoryMock = new();
        private readonly CategoriesService _service;

        public CategoriesServiceTests()
        {
            _service = new CategoriesService(_categoriesRepositoryMock.Object);
        }

        // ---------- Get ----------

        [Fact]
        public async Task Get_ReturnsCategoriesFromRepository()
        {
            List<Category> categories =
            [
                new() { Id = 1, CategoryName = "swimming" },
                new() { Id = 2, CategoryName = "running" }
            ];
            _categoriesRepositoryMock.Setup(r => r.Get()).ReturnsAsync(categories);

            IEnumerable<Category> result = await _service.Get();

            Assert.Same(categories, result);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmptyList()
        {
            _categoriesRepositoryMock.Setup(r => r.Get()).ReturnsAsync([]);

            IEnumerable<Category> result = await _service.Get();

            Assert.Empty(result);
        }
    }
}
