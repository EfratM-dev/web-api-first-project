using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Unit
{
    public class OrdersRepositoryTests : IDisposable
    {
        private readonly storeDBContext _context = InMemoryContextFactory.Create();
        private readonly OrdersRepository _repository;
        private readonly User _user = TestData.User();
        private readonly Product _snorkel;
        private readonly Product _goggles;

        public OrdersRepositoryTests()
        {
            Category swimming = TestData.Category("swimming");
            _snorkel = TestData.Product(swimming, "snorkel", 52m);
            _goggles = TestData.Product(swimming, "swim_goggles", 36m);
            _context.AddRange(_user, _snorkel, _goggles);
            _context.SaveChanges();

            _repository = new OrdersRepository(_context, new ProductsRepository(_context));
        }

        // ---------- Post ----------

        [Fact]
        public async Task Post_SavesOrderAndAssignsId()
        {
            Order order = TestData.Order(_user, (_snorkel, 1), (_goggles, 2));

            Order result = await _repository.Post(order);

            Assert.True(result.Id > 0);
            Assert.Equal(124m, result.OrderSum);
        }

        [Fact]
        public async Task Post_SavesOrderItemsLinkedToOrder()
        {
            Order order = TestData.Order(_user, (_snorkel, 1), (_goggles, 2));

            Order result = await _repository.Post(order);

            List<OrderItem> savedItems = await _context.OrderItems.Where(i => i.OrderId == result.Id).ToListAsync();
            Assert.Equal(2, savedItems.Count);
            Assert.Contains(savedItems, i => i.ProductId == _goggles.Id && i.Quantity == 2);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_OrderExists_ReturnsOrder()
        {
            Order saved = await _repository.Post(TestData.Order(_user, (_snorkel, 1)));
            _context.ChangeTracker.Clear();

            Order result = await _repository.GetById(saved.Id);

            Assert.Equal(_user.Id, result.UserId);
            Assert.Equal(52m, result.OrderSum);
        }

        [Fact]
        public async Task GetById_OrderExists_LoadsOrderItemsWithProducts()
        {
            Order saved = await _repository.Post(TestData.Order(_user, (_snorkel, 1), (_goggles, 2)));
            _context.ChangeTracker.Clear();

            Order result = await _repository.GetById(saved.Id);

            Assert.Equal(2, result.OrderItems.Count);
            Assert.All(result.OrderItems, item => Assert.NotNull(item.Product));
            Assert.Contains(result.OrderItems, item => item.Product.ProductName == "swim_goggles" && item.Quantity == 2);
        }

        [Fact]
        public async Task GetById_OrderDoesNotExist_ReturnsNull()
        {
            Order result = await _repository.GetById(9999);

            Assert.Null(result);
        }

        [Fact]
        public async Task Post_OrderWithProductIdsOnly_ReturnsItemsWithProductsLoaded()
        {
            Order order = CreateOrderFromIds((_snorkel.Id, 1), (_goggles.Id, 2));
            _context.ChangeTracker.Clear();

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

        public void Dispose() => _context.Dispose();
    }
}
