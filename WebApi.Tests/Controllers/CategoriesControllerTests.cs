using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace WebApi.Tests.Controllers
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoriesService> _categoriesServiceMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly CategoriesController _controller;

        public CategoriesControllerTests()
        {
            _controller = new CategoriesController(_categoriesServiceMock.Object, _mapperMock.Object);
        }

        // ---------- GET api/Categories ----------

        [Fact]
        public async Task Get_ReturnsOkWithMappedCategories()
        {
            List<Category> categories =
            [
                new() { Id = 1, CategoryName = "swimming" },
                new() { Id = 2, CategoryName = "running" }
            ];
            List<CategoryDTO> expectedDtos = [new(1, "swimming"), new(2, "running")];
            _categoriesServiceMock.Setup(s => s.Get()).ReturnsAsync(categories);
            _mapperMock.Setup(m => m.Map<IEnumerable<CategoryDTO>>(categories)).Returns(expectedDtos);

            ActionResult<IEnumerable<CategoryDTO>> result = await _controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(expectedDtos, ok.Value);
        }

        [Fact]
        public async Task Get_CallsServiceOnce()
        {
            _categoriesServiceMock.Setup(s => s.Get()).ReturnsAsync([]);

            await _controller.Get();

            _categoriesServiceMock.Verify(s => s.Get(), Times.Once);
        }
    }
}
