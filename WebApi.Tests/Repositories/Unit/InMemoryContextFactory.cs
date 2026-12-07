using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public static class InMemoryContextFactory
    {
        // A unique database name gives every test its own empty, isolated database.
        public static storeDBContext Create() =>
            new(new DbContextOptionsBuilder<storeDBContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);
    }
}
