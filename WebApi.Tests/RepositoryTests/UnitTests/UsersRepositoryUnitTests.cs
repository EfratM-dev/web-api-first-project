using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repository;

namespace WebApi.Tests.RepositoryTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class UsersRepositoryUnitTests
    {
        private readonly TestFixture _fixture;
        private readonly Mock<storeDBContext> _mockContext;
        private readonly UsersRepository _usersRepository;

        public UsersRepositoryUnitTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockContext = fixture.CreateMockContext();
            _usersRepository = new UsersRepository(_mockContext.Object);
        }

        private Mock<DbSet<User>> MockUsers => Mock.Get(_mockContext.Object.Users);

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            // Act
            var result = await _usersRepository.GetById(_fixture.Miriam.Id);

            // Assert
            Assert.Same(_fixture.Miriam, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _usersRepository.GetById(TestFixture.NonExistingId);

            // Assert
            Assert.Null(result);
        }

        // Login

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var loginUser = new LoginUser { Email = _fixture.Miriam.Email, Password = _fixture.Miriam.Password };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.Same(_fixture.Miriam, result);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            // Arrange
            var loginUser = new LoginUser { Email = _fixture.Miriam.Email, Password = "wrongPassword" };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Login_UnknownEmail_ReturnsNull()
        {
            // Arrange
            var loginUser = new LoginUser { Email = "unknown@example.com", Password = _fixture.Miriam.Password };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidUser_AddsSavesAndReturnsUser()
        {
            // Arrange
            var newUser = TestFixture.CreateUser();

            // Act
            var result = await _usersRepository.Post(newUser);

            // Assert
            Assert.Same(newUser, result);
            MockUsers.Verify(users => users.AddAsync(newUser, It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Post_SaveFails_ThrowsDbUpdateException()
        {
            // Arrange
            _mockContext
                .Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _usersRepository.Post(TestFixture.CreateUser()));
        }

        // IsEmailExist

        [Fact]
        public async Task IsEmailExist_EmailUsedByAnotherUser_ReturnsTrue()
        {
            // Act
            var result = await _usersRepository.IsEmailExist(_fixture.Miriam.Email, id: _fixture.Sara.Id);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailNotUsed_ReturnsFalse()
        {
            // Act
            var result = await _usersRepository.IsEmailExist("free@example.com");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailUsedBySameUser_ReturnsFalse()
        {
            // Act
            var result = await _usersRepository.IsEmailExist(_fixture.Miriam.Email, id: _fixture.Miriam.Id);

            // Assert
            Assert.False(result);
        }

        // Put

        [Fact]
        public async Task Put_ExistingUser_SetsIdUpdatesAndSaves()
        {
            // Arrange
            var userToUpdate = TestFixture.CreateUser(email: "updated@example.com");

            // Act
            await _usersRepository.Put(_fixture.Miriam.Id, userToUpdate);

            // Assert
            Assert.Equal(_fixture.Miriam.Id, userToUpdate.Id);
            MockUsers.Verify(users => users.Update(userToUpdate), Times.Once);
            _mockContext.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Put_SaveFails_ThrowsDbUpdateConcurrencyException()
        {
            // Arrange
            _mockContext
                .Setup(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateConcurrencyException());

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => _usersRepository.Put(TestFixture.NonExistingId, TestFixture.CreateUser()));
        }
    }
}
