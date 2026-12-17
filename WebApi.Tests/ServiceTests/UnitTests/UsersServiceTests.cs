using Entities;
using Moq;
using Repository;
using Services;

namespace WebApi.Tests.ServiceTests.UnitTests
{
    [Collection(TestCollection.Name)]
    public class UsersServiceTests
    {
        private const string EmailExistsMessage = "Email already exist";

        private readonly TestFixture _fixture;
        private readonly Mock<IUsersRepository> _mockUsersRepository;
        private readonly UsersService _usersService;

        public UsersServiceTests(TestFixture fixture)
        {
            _fixture = fixture;
            _mockUsersRepository = fixture.CreateMockUsersRepository();
            _usersService = new UsersService(_mockUsersRepository.Object);
        }

        // GetById

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            // Act
            var result = await _usersService.GetById(_fixture.Miriam.Id);

            // Assert
            Assert.Same(_fixture.Miriam, result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            // Act
            var result = await _usersService.GetById(TestFixture.NonExistingId);

            // Assert
            Assert.Null(result);
        }

        // Login

        [Fact]
        public async Task Login_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var loginUser = new LoginUser { Email = _fixture.Sara.Email, Password = _fixture.Sara.Password };

            // Act
            var result = await _usersService.Login(loginUser);

            // Assert
            Assert.Same(_fixture.Sara, result);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            // Arrange
            var loginUser = new LoginUser { Email = _fixture.Sara.Email, Password = "wrongPassword" };

            // Act
            var result = await _usersService.Login(loginUser);

            // Assert
            Assert.Null(result);
        }

        // Post

        [Fact]
        public async Task Post_NewEmail_SavesAndReturnsUser()
        {
            // Arrange
            var newUser = TestFixture.CreateUser(email: "new@example.com");

            // Act
            var result = await _usersService.Post(newUser);

            // Assert
            Assert.Same(newUser, result);
            _mockUsersRepository.Verify(repository => repository.Post(newUser), Times.Once);
        }

        [Fact]
        public async Task Post_EmailAlreadyExists_ThrowsAndDoesNotSave()
        {
            // Arrange
            var newUser = TestFixture.CreateUser(email: _fixture.Miriam.Email);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => _usersService.Post(newUser));

            // Assert
            Assert.Equal(EmailExistsMessage, exception.Message);
            _mockUsersRepository.Verify(repository => repository.Post(It.IsAny<User>()), Times.Never);
        }

        // Put

        [Fact]
        public async Task Put_NewEmail_UpdatesUser()
        {
            // Arrange
            var userToUpdate = TestFixture.CreateUser(email: "new@example.com");

            // Act
            await _usersService.Put(_fixture.Miriam.Id, userToUpdate);

            // Assert
            _mockUsersRepository.Verify(repository => repository.Put(_fixture.Miriam.Id, userToUpdate), Times.Once);
        }

        [Fact]
        public async Task Put_KeepsOwnEmail_UpdatesUser()
        {
            // Arrange
            var userToUpdate = TestFixture.CreateUser(email: _fixture.Miriam.Email);

            // Act
            await _usersService.Put(_fixture.Miriam.Id, userToUpdate);

            // Assert
            _mockUsersRepository.Verify(repository => repository.Put(_fixture.Miriam.Id, userToUpdate), Times.Once);
        }

        [Fact]
        public async Task Put_EmailUsedByAnotherUser_ThrowsAndDoesNotUpdate()
        {
            // Arrange
            var userToUpdate = TestFixture.CreateUser(email: _fixture.Sara.Email);

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(() => _usersService.Put(_fixture.Miriam.Id, userToUpdate));

            // Assert
            Assert.Equal(EmailExistsMessage, exception.Message);
            _mockUsersRepository.Verify(repository => repository.Put(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }
    }
}
