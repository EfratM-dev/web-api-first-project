using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.ControllerTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class CategoriesControllerTests
    {
        private readonly TestFixture _fixture;
        private readonly Mock<ICategoriesService> _mockCategoriesService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CategoriesController _categoriesController;

        public CategoriesControllerTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockCategoriesService = fixture.CreateMockCategoriesService();
            _mockMapper = new Mock<IMapper>();
            _categoriesController = new CategoriesController(_mockCategoriesService.Object, _mockMapper.Object);
        }

        private List<CategoryDTO> SetupMapToCategoryDtos(IEnumerable<Category> categories)
        {
            var categoryDtos = categories.Select(TestFixture.ToCategoryDto).ToList();
            _mockMapper.Setup(mapper => mapper.Map<IEnumerable<CategoryDTO>>(categories)).Returns(categoryDtos);
            return categoryDtos;
        }

        // Get

        [Fact]
        public async Task Get_CategoriesExist_ReturnsOkWithAllCategories()
        {
            // Arrange
            var expectedDtos = SetupMapToCategoryDtos(_fixture.Categories);

            // Act
            var result = await _categoriesController.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedDtos, okResult.Value);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            // Arrange
            IEnumerable<Category> noCategories = [];
            _mockCategoriesService.Setup(service => service.Get()).ReturnsAsync(noCategories);
            SetupMapToCategoryDtos(noCategories);

            // Act
            var result = await _categoriesController.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(okResult.Value));
        }
    }
}
