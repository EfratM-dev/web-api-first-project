using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.ServiceTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class CategoriesServiceTests
    {
        private readonly TestFixture _fixture;
        private readonly Mock<ICategoriesRepository> _mockCategoriesRepository;
        private readonly CategoriesService _categoriesService;

        public CategoriesServiceTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockCategoriesRepository = fixture.CreateMockCategoriesRepository();
            _categoriesService = new CategoriesService(_mockCategoriesRepository.Object);
        }

        // Get

        [Fact]
        public async Task Get_CategoriesExist_ReturnsCategoriesFromRepository()
        {
            // Act
            var result = await _categoriesService.Get();

            // Assert
            Assert.Equal(_fixture.Categories, result);
            _mockCategoriesRepository.Verify(repository => repository.Get(), Times.Once);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsEmpty()
        {
            // Arrange
            _mockCategoriesRepository.Setup(repository => repository.Get()).ReturnsAsync(new List<Category>());

            // Act
            var result = await _categoriesService.Get();

            // Assert
            Assert.Empty(result);
        }
    }
}
