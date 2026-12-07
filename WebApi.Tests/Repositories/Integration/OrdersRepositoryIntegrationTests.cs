using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Integration
{
    [Collection(SqlServerCollection.Name)]
    [Trait("Category", "Integration")]
    public class OrdersRepositoryIntegrationTests : SqlServerIntegrationTest
    {
        private readonly OrdersRepository _repository;
        private readonly User _user = TestData.User();
        private readonly Product _snorkel;
        private readonly Product _goggles;

        public OrdersRepositoryIntegrationTests(SqlServerDatabaseFixture database) : base(database)
        {
            Category swimming = TestData.Category("swimming");
            _snorkel = TestData.Product(swimming, "snorkel", 52m);
            _goggles = TestData.Product(swimming, "swim_goggles", 36m);
            Context.AddRange(_user, _snorkel, _goggles);
            Context.SaveChanges();

            _repository = new OrdersRepository(Context, new ProductsRepository(Context));
        }

        [Fact]
        public async Task Post_SavesOrderAndItemsWithValidForeignKeys()
        {
            Order result = await _repository.Post(TestData.Order(_user, (_snorkel, 1), (_goggles, 2)));

            Context.ChangeTracker.Clear();
            List<OrderItem> savedItems = await Context.OrderItems.Where(i => i.OrderId == result.Id).ToListAsync();
            Assert.True(result.Id > 0);
            Assert.Equal(2, savedItems.Count);
            Assert.Contains(savedItems, i => i.ProductId == _snorkel.Id && i.Quantity == 1);
            Assert.Contains(savedItems, i => i.ProductId == _goggles.Id && i.Quantity == 2);
        }

        [Fact]
        public async Task GetById_ReadsOrderBackFromDatabase()
        {
            Order saved = await _repository.Post(TestData.Order(_user, (_snorkel, 1), (_goggles, 2)));
            Context.ChangeTracker.Clear();

            Order result = await _repository.GetById(saved.Id);

            Assert.Equal(_user.Id, result.UserId);
            Assert.Equal(124m, result.OrderSum);
            Assert.Equal(new DateOnly(2026, 12, 5), result.Date);
            Assert.Equal(2, result.OrderItems.Count);
            Assert.Contains(result.OrderItems, item => item.Product.ProductName == "snorkel" && item.Product.Price == 52m);
        }

        [Fact]
        public async Task GetById_OrderDoesNotExist_ReturnsNull()
        {
            Order result = await _repository.GetById(int.MaxValue);

            Assert.Null(result);
        }

        [Fact]
        public async Task Post_OrderWithProductIdsOnly_ReturnsItemsWithProductsLoaded()
        {
            Order order = CreateOrderFromIds((_snorkel.Id, 1), (_goggles.Id, 2));
            Context.ChangeTracker.Clear();

            Order result = await _repository.Post(order);

            Assert.Contains(result.OrderItems, item => item.Product.ProductName == "snorkel" && item.Product.Price == 52m);
            Assert.Contains(result.OrderItems, item => item.Product.ProductName == "swim_goggles" && item.Product.Price == 36m);
        }

        // Like a real request: AutoMapper fills only ProductId and Quantity, not the Product object.
        private Order CreateOrderFromIds(params (int ProductId, int Quantity)[] items) =>
            new()
            {
                UserId = _user.Id,
                Date = new DateOnly(2026, 12, 5),
                OrderSum = 124m,
                OrderItems = items.Select(item => new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity }).ToList()
            };
    }
}
