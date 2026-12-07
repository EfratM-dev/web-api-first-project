using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.Services
{
    public class UsersServiceTests
    {
        private const string DuplicateEmailMessage = "Email already exist";

        private readonly Mock<IUsersRepository> _usersRepositoryMock = new();
        private readonly UsersService _service;

        public UsersServiceTests()
        {
            _service = new UsersService(_usersRepositoryMock.Object);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_ReturnsUserFromRepository()
        {
            User user = CreateUser(id: 1);
            _usersRepositoryMock.Setup(r => r.GetById(1)).ReturnsAsync(user);

            User result = await _service.GetById(1);

            Assert.Same(user, result);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_NewEmail_SavesAndReturnsUser()
        {
            User newUser = CreateUser(id: 0);
            User savedUser = CreateUser(id: 7);
            _usersRepositoryMock.Setup(r => r.IsEmailExist(newUser.Email, 0)).ReturnsAsync(false);
            _usersRepositoryMock.Setup(r => r.Post(newUser)).ReturnsAsync(savedUser);

            User result = await _service.Post(newUser);

            Assert.Same(savedUser, result);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_ThrowsAndDoesNotSave()
        {
            User newUser = CreateUser(id: 0);
            _usersRepositoryMock.Setup(r => r.IsEmailExist(newUser.Email, 0)).ReturnsAsync(true);

            Exception exception = await Assert.ThrowsAsync<Exception>(() => _service.Post(newUser));

            Assert.Equal(DuplicateEmailMessage, exception.Message);
            _usersRepositoryMock.Verify(r => r.Post(It.IsAny<User>()), Times.Never);
        }

        // ---------- Login ----------

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUserFromRepository()
        {
            LoginUser loginUser = new() { Email = "efrat@test.com", Password = "Str0ng!Passw0rd" };
            User user = CreateUser(id: 1);
            _usersRepositoryMock.Setup(r => r.Login(loginUser)).ReturnsAsync(user);

            User result = await _service.Login(loginUser);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNull()
        {
            LoginUser loginUser = new() { Email = "efrat@test.com", Password = "wrong" };
            _usersRepositoryMock.Setup(r => r.Login(loginUser)).ReturnsAsync((User)null!);

            User result = await _service.Login(loginUser);

            Assert.Null(result);
        }

        // ---------- Put ----------

        [Fact]
        public async Task Put_EmailNotUsedByAnotherUser_UpdatesUser()
        {
            User userToUpdate = CreateUser(id: 0);
            _usersRepositoryMock.Setup(r => r.IsEmailExist(userToUpdate.Email, 5)).ReturnsAsync(false);

            await _service.Put(5, userToUpdate);

            _usersRepositoryMock.Verify(r => r.Put(5, userToUpdate), Times.Once);
        }

        [Fact]
        public async Task Put_EmailUsedByAnotherUser_ThrowsAndDoesNotUpdate()
        {
            User userToUpdate = CreateUser(id: 0);
            _usersRepositoryMock.Setup(r => r.IsEmailExist(userToUpdate.Email, 5)).ReturnsAsync(true);

            Exception exception = await Assert.ThrowsAsync<Exception>(() => _service.Put(5, userToUpdate));

            Assert.Equal(DuplicateEmailMessage, exception.Message);
            _usersRepositoryMock.Verify(r => r.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Put_ChecksEmailExcludingTheUpdatedUser()
        {
            User userToUpdate = CreateUser(id: 0);
            _usersRepositoryMock.Setup(r => r.IsEmailExist(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(false);

            await _service.Put(5, userToUpdate);

            _usersRepositoryMock.Verify(r => r.IsEmailExist(userToUpdate.Email, 5), Times.Once);
        }

        // ---------- Test data ----------

        private static User CreateUser(int id) =>
            new() { Id = id, Email = "efrat@test.com", FirstName = "Efrat", LastName = "Medan", Password = "Str0ng!Passw0rd" };
    }
}
