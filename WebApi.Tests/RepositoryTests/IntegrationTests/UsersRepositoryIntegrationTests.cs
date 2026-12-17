using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.RepositoryTests.IntegrationTests
{
    [Collection(TestCollection.Name)]
    [Trait("Category", "Integration")]
    public class UsersRepositoryIntegrationTests : IAsyncLifetime
    {
        private readonly TestFixture _fixture;
        private storeDBContext _dbContext = null!;
        private UsersRepository _usersRepository = null!;

        public UsersRepositoryIntegrationTests(TestFixture fixture)
        {
            _fixture = fixture;
        }

        public async Task InitializeAsync()
        {
            _dbContext = await _fixture.CreateTestDbContextInTransactionAsync();
            _usersRepository = new UsersRepository(_dbContext);
        }

        public async Task DisposeAsync() => await _dbContext.DisposeAsync();

        private async Task<User> AddUserToDatabaseAsync(string email = "test@example.com", string password = "password")
        {
            var user = TestFixture.CreateUser(email: email, password: password);
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            _dbContext.ChangeTracker.Clear();
            return user;
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            // Arrange
            var user = await AddUserToDatabaseAsync();

            // Act
            var result = await _usersRepository.GetById(user.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Email, result.Email);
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
            var user = await AddUserToDatabaseAsync();
            var loginUser = new LoginUser { Email = user.Email, Password = user.Password };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            // Arrange
            var user = await AddUserToDatabaseAsync();
            var loginUser = new LoginUser { Email = user.Email, Password = "wrongPassword" };

            // Act
            var result = await _usersRepository.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_ValidUser_SavesUserAndDatabaseAssignsId()
        {
            // Arrange
            var newUser = TestFixture.CreateUser(email: "new@example.com");

            // Act
            var result = await _usersRepository.Post(newUser);

            // Assert
            Assert.NotEqual(0, result.Id);
            _dbContext.ChangeTracker.Clear();
            var savedUser = await _dbContext.Users.FindAsync(result.Id);
            Assert.NotNull(savedUser);
            Assert.Equal("new@example.com", savedUser.Email);
        }

        [Fact]
        public async Task Post_MissingRequiredField_ThrowsDbUpdateException()
        {
            // Arrange
            var invalidUser = TestFixture.CreateUser();
            invalidUser.FirstName = null!;

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateException>(() => _usersRepository.Post(invalidUser));
        }

        // IsEmailExist

        [Fact]
        public async Task IsEmailExist_EmailUsedByAnotherUser_ReturnsTrue()
        {
            // Arrange
            var existingUser = await AddUserToDatabaseAsync(email: "taken@example.com");
            var anotherUser = await AddUserToDatabaseAsync(email: "other@example.com");

            // Act
            var result = await _usersRepository.IsEmailExist(existingUser.Email, anotherUser.Id);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailNotUsed_ReturnsFalse()
        {
            // Arrange
            await AddUserToDatabaseAsync(email: "taken@example.com");

            // Act
            var result = await _usersRepository.IsEmailExist("free@example.com");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task IsEmailExist_EmailUsedBySameUser_ReturnsFalse()
        {
            // Arrange
            var user = await AddUserToDatabaseAsync(email: "mine@example.com");

            // Act
            var result = await _usersRepository.IsEmailExist(user.Email, user.Id);

            // Assert
            Assert.False(result);
        }

        // Put

        [Fact]
        public async Task Put_ExistingUser_SavesChanges()
        {
            // Arrange
            var user = await AddUserToDatabaseAsync(email: "before@example.com");
            var userToUpdate = TestFixture.CreateUser(email: "after@example.com");

            // Act
            await _usersRepository.Put(user.Id, userToUpdate);

            // Assert
            _dbContext.ChangeTracker.Clear();
            var savedUser = await _dbContext.Users.FindAsync(user.Id);
            Assert.NotNull(savedUser);
            Assert.Equal("after@example.com", savedUser.Email);
        }

        [Fact]
        public async Task Put_NonExistingId_ThrowsDbUpdateConcurrencyException()
        {
            // Arrange
            var userToUpdate = TestFixture.CreateUser();

            // Act & Assert
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => _usersRepository.Put(TestFixture.NonExistingId, userToUpdate));
        }
    }
}
