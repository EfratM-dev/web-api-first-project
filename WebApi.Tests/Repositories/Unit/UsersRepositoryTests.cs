using Entities;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class UsersRepositoryTests : IDisposable
    {
        private readonly storeDBContext _context = InMemoryContextFactory.Create();
        private readonly UsersRepository _repository;

        public UsersRepositoryTests()
        {
            _repository = new UsersRepository(_context);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_UserExists_ReturnsUser()
        {
            User user = await SaveUserAsync("efrat@test.com");

            User result = await _repository.GetById(user.Id);

            Assert.Equal("efrat@test.com", result.Email);
        }

        [Fact]
        public async Task GetById_UserDoesNotExist_ReturnsNull()
        {
            User result = await _repository.GetById(9999);

            Assert.Null(result);
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_SavesUserAndAssignsId()
        {
            User newUser = TestData.User("new@test.com");

            User result = await _repository.Post(newUser);

            Assert.True(result.Id > 0);
            Assert.Single(_context.Users, u => u.Email == "new@test.com");
        }

        // ---------- IsEmailExist ----------

        [Fact]
        public async Task IsEmailExist_EmailUsed_ReturnsTrue()
        {
            await SaveUserAsync("efrat@test.com");

            bool exists = await _repository.IsEmailExist("efrat@test.com");

            Assert.True(exists);
        }

        [Fact]
        public async Task IsEmailExist_EmailNotUsed_ReturnsFalse()
        {
            await SaveUserAsync("efrat@test.com");

            bool exists = await _repository.IsEmailExist("other@test.com");

            Assert.False(exists);
        }

        [Fact]
        public async Task IsEmailExist_EmailUsedOnlyByTheSameUser_ReturnsFalse()
        {
            User user = await SaveUserAsync("efrat@test.com");

            bool exists = await _repository.IsEmailExist("efrat@test.com", user.Id);

            Assert.False(exists);
        }

        [Fact]
        public async Task IsEmailExist_EmailUsedByAnotherUser_ReturnsTrue()
        {
            await SaveUserAsync("efrat@test.com");
            User otherUser = await SaveUserAsync("esti@test.com");

            bool exists = await _repository.IsEmailExist("efrat@test.com", otherUser.Id);

            Assert.True(exists);
        }

        // ---------- Login ----------

        [Fact]
        public async Task Login_CorrectEmailAndPassword_ReturnsUser()
        {
            User user = await SaveUserAsync("efrat@test.com", "Str0ng!Passw0rd");

            User result = await _repository.Login(new LoginUser { Email = "efrat@test.com", Password = "Str0ng!Passw0rd" });

            Assert.Equal(user.Id, result.Id);
        }

        [Theory]
        [InlineData("efrat@test.com", "wrong")]
        [InlineData("wrong@test.com", "Str0ng!Passw0rd")]
        public async Task Login_WrongEmailOrPassword_ReturnsNull(string email, string password)
        {
            await SaveUserAsync("efrat@test.com", "Str0ng!Passw0rd");

            User result = await _repository.Login(new LoginUser { Email = email, Password = password });

            Assert.Null(result);
        }

        // ---------- Put ----------

        [Fact]
        public async Task Put_ExistingUser_UpdatesFields()
        {
            User user = await SaveUserAsync("efrat@test.com");
            _context.ChangeTracker.Clear();
            User changes = new() { Email = "new@test.com", FirstName = "Esti", LastName = "Buchbut", Password = "N3w!Passw0rd" };

            await _repository.Put(user.Id, changes);

            _context.ChangeTracker.Clear();
            User saved = _context.Users.Single(u => u.Id == user.Id);
            Assert.Equal("new@test.com", saved.Email);
            Assert.Equal("Esti", saved.FirstName);
            Assert.Equal("Buchbut", saved.LastName);
        }

        // ---------- Helpers ----------

        private async Task<User> SaveUserAsync(string email, string password = "Str0ng!Passw0rd")
        {
            User user = TestData.User(email, password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public void Dispose() => _context.Dispose();
    }
}
