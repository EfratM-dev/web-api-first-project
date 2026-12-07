using Entities;
using Repository;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(SqlServerCollection.Name)]
    [Trait("Category", "Integration")]
    public class UsersRepositoryIntegrationTests : SqlServerIntegrationTest
    {
        private readonly UsersRepository _repository;

        public UsersRepositoryIntegrationTests(SqlServerDatabaseFixture database) : base(database)
        {
            _repository = new UsersRepository(Context);
        }

        [Fact]
        public async Task Post_SavesUserAndDatabaseAssignsId()
        {
            User result = await _repository.Post(TestData.User("new@test.com"));

            Context.ChangeTracker.Clear();
            User saved = await _repository.GetById(result.Id);
            Assert.True(result.Id > 0);
            Assert.Equal("new@test.com", saved.Email);
        }

        [Fact]
        public async Task IsEmailExist_ChecksOtherUsersOnly()
        {
            User efrat = await _repository.Post(TestData.User("efrat@test.com"));
            User esti = await _repository.Post(TestData.User("esti@test.com"));

            Assert.True(await _repository.IsEmailExist("efrat@test.com"));
            Assert.False(await _repository.IsEmailExist("efrat@test.com", efrat.Id));
            Assert.True(await _repository.IsEmailExist("efrat@test.com", esti.Id));
            Assert.False(await _repository.IsEmailExist("nobody@test.com"));
        }

        [Fact]
        public async Task Login_CorrectAndWrongCredentials()
        {
            User user = await _repository.Post(TestData.User("efrat@test.com", "Str0ng!Passw0rd"));

            User? valid = await _repository.Login(new LoginUser { Email = "efrat@test.com", Password = "Str0ng!Passw0rd" });
            User? wrongPassword = await _repository.Login(new LoginUser { Email = "efrat@test.com", Password = "wrong" });

            Assert.Equal(user.Id, valid?.Id);
            Assert.Null(wrongPassword);
        }

        [Fact]
        public async Task Put_SavesChangesToDatabase()
        {
            User user = await _repository.Post(TestData.User("efrat@test.com"));
            Context.ChangeTracker.Clear();
            User changes = new() { Email = "new@test.com", FirstName = "Esti", LastName = "Buchbut", Password = "N3w!Passw0rd" };

            await _repository.Put(user.Id, changes);

            Context.ChangeTracker.Clear();
            User saved = await _repository.GetById(user.Id);
            Assert.Equal("new@test.com", saved.Email);
            Assert.Equal("Esti", saved.FirstName);
        }
    }
}
