using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.EntityFrameworkCore;
using Repository;
using Services;

namespace WebApi.Tests
{
    // Created once and shared by every test class in the "Tests" collection (all layers).
    // Unit tests get seed data and fresh mocks; integration tests get a context on a real SQL Server test database.
    public class TestFixture : IAsyncLifetime
    {
        public const int NonExistingId = 99;

        // Set the TEST_SQL_SERVER environment variable to run the integration tests against another server.
        private const string DefaultSqlServer = "DESKTOP-4G5A9E";
        private const string TestDatabaseName = "storeDB_Tests";

        private readonly Lazy<Task> _testDatabaseCreation;

        public TestFixture()
        {
            // Lazy, so the database is created only when an integration test needs it and unit tests run without SQL Server.
            _testDatabaseCreation = new Lazy<Task>(RecreateTestDatabaseAsync);
            _catalog = CreateCatalog(withIds: true);
            MiriamOrder = CreateOrder(id: 1, Miriam, (Milk, 2), (Bread, 1));   // sum 2*6 + 12 = 24
            SaraOrder = CreateOrder(id: 2, Sara, (Cheese, 1));                 // sum 25
        }

        public static readonly DateOnly OrderDate = new(2026, 12, 1);

        // Builds an order with its items linked both ways, and an OrderSum that matches the items.
        // Use id 0 for an order a test creates or saves, so the shared seed orders stay untouched.
        public static Order CreateOrder(int id, User user, params (Product Product, int Quantity)[] items)
        {
            var order = new Order
            {
                Id = id,
                UserId = user.Id,
                User = user,
                Date = OrderDate,
                OrderSum = items.Sum(item => item.Product.Price * item.Quantity)
            };

            foreach (var (product, quantity) in items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    OrderId = id,
                    Order = order,
                    ProductId = product.Id,
                    Product = product,
                    Quantity = quantity
                });
            }

            return order;
        }

        // For saving to the test database: keeps only the user and product ids, without their objects,
        // so EF inserts just the order and its items, not the (already saved) user and products again.
        public static Order CreateOrderToSave(User user, params (Product Product, int Quantity)[] items)
        {
            var order = CreateOrder(id: 0, user, items);
            order.User = null!;
            foreach (var orderItem in order.OrderItems)
            {
                orderItem.Product = null!;
            }
            return order;
        }

        public Order MiriamOrder { get; }
        public Order SaraOrder { get; }

        public IReadOnlyList<Order> Orders => [MiriamOrder, SaraOrder];

        // Chosen so every product filter keeps some products and drops others. Prices are all different, to make the order clear.
        // withIds: false leaves every id 0, so SQL Server can assign them when the catalog is saved.
        private static Catalog CreateCatalog(bool withIds)
        {
            int Id(int id) => withIds ? id : 0;

            var dairy = new Category { Id = Id(1), CategoryName = "Dairy" };
            var bakery = new Category { Id = Id(2), CategoryName = "Bakery" };

            return new Catalog(
                Dairy: dairy,
                Bakery: bakery,
                Milk: CreateProduct(Id(1), "Milk", dairy, price: 6, description: "fresh milk"),
                ChocolateMilk: CreateProduct(Id(2), "Chocolate Milk", dairy, price: 15, description: "sweet drink"),
                Cheese: CreateProduct(Id(3), "Cheese", dairy, price: 25, description: "yellow cheese"),
                Bread: CreateProduct(Id(4), "Bread", bakery, price: 12, description: "fresh bread"),
                ChocolateCake: CreateProduct(Id(5), "Chocolate Cake", bakery, price: 40, description: "sweet cake"));
        }

        public static Product CreateProduct(int id, string name, Category category, decimal price, string description) =>
            new()
            {
                Id = id,
                ProductName = name,
                CategoryId = category.Id,
                Category = category,
                Price = price,
                Description = description,
                ImageName = $"{name}.png"
            };

        public User Miriam { get; } = CreateUser(id: 1, email: "miriam@example.com", password: "password");
        public User Sara { get; } = CreateUser(id: 2, email: "sara@example.com", password: "12345");

        public IReadOnlyList<User> Users => [Miriam, Sara];

        private readonly Catalog _catalog;

        public Category Dairy => _catalog.Dairy;
        public Category Bakery => _catalog.Bakery;
        public IReadOnlyList<Category> Categories => _catalog.Categories;

        public Product Milk => _catalog.Milk;
        public Product ChocolateMilk => _catalog.ChocolateMilk;
        public Product Cheese => _catalog.Cheese;
        public Product Bread => _catalog.Bread;
        public Product ChocolateCake => _catalog.ChocolateCake;
        public IReadOnlyList<Product> Products => _catalog.Products;

        public string TestDatabaseConnectionString { get; } =
            $"Data Source={Environment.GetEnvironmentVariable("TEST_SQL_SERVER") ?? DefaultSqlServer};" +
            $"Initial Catalog={TestDatabaseName};Integrated Security=True;Trust Server Certificate=True";

        // Use for any user a test changes or saves, so the shared seed users stay untouched.
        public static User CreateUser(int id = 0, string email = "new@example.com", string password = "password") =>
            new() { Id = id, FirstName = "Test", LastName = "User", Email = email, Password = password };

        // A request record like the one RatingMiddleware builds; pass a longer path to break the column's max length (50).
        public static Rating CreateRating(string path = "/api/Products") =>
            new()
            {
                Host = "localhost:5000",
                Method = "GET",
                Path = path,
                Referer = "http://localhost:5000/index.html",
                UserAgent = "Mozilla/5.0",
                RecordDate = new DateTime(2026, 12, 1, 10, 30, 0)
            };

        // Controllers

        // Same value as "passwordStrength" in WebApi/appsettings.json.
        public const int RequiredPasswordStrength = 3;
        public const string StrongPassword = "Str0ng!Passw0rd#2026";
        public const string WeakPassword = "123";

        public static FromUserDTO CreateFromUserDto(string email = "new@example.com", string password = StrongPassword) =>
            new(email, "Test", "User", password);

        public static ToUserDTO ToUserDto(User user) => new(user.Id, user.Email, user.FirstName, user.LastName);

        public static IConfiguration CreateConfiguration() =>
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["passwordStrength"] = RequiredPasswordStrength.ToString()
                })
                .Build();

        public static Mock<IPasswordsService> CreateMockPasswordsService()
        {
            var mockPasswordsService = new Mock<IPasswordsService>();
            mockPasswordsService.Setup(service => service.Post(StrongPassword)).Returns(RequiredPasswordStrength + 1);
            mockPasswordsService.Setup(service => service.Post(WeakPassword)).Returns(RequiredPasswordStrength - 1);
            return mockPasswordsService;
        }

        public static FromOrderDTO ToFromOrderDto(Order order) =>
            new(order.Date, order.OrderSum, order.UserId,
                order.OrderItems.Select(item => new FromOrderItemDTO(item.ProductId, item.Quantity)).ToList());

        public static ToOrderDTO ToOrderDto(Order order) =>
            new(order.Id, order.Date, order.OrderSum, order.UserId,
                order.OrderItems.Select(item => new ToOrderItemDTO(item.Product.ProductName, item.Quantity, item.Product.Price)).ToList());

        // Finds the seed orders by id; Post returns the order it was given.
        public Mock<IOrdersService> CreateMockOrdersService()
        {
            var mockOrdersService = new Mock<IOrdersService>();

            mockOrdersService
                .Setup(service => service.GetById(It.IsAny<int>()))
                .ReturnsAsync((int id) => Orders.FirstOrDefault(order => order.Id == id)!);
            mockOrdersService
                .Setup(service => service.Post(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            return mockOrdersService;
        }

        public static CategoryDTO ToCategoryDto(Category category) => new(category.Id, category.CategoryName);

        public Mock<ICategoriesService> CreateMockCategoriesService()
        {
            var mockCategoriesService = new Mock<ICategoriesService>();
            mockCategoriesService.Setup(service => service.Get()).ReturnsAsync(Categories);
            return mockCategoriesService;
        }

        public static ProductDTO ToProductDto(Product product) =>
            new(product.Id, product.ProductName, product.Category.CategoryName, product.Price);

        // Finds the seed products by id; Get returns all of them whatever the filters.
        public Mock<IProductsService> CreateMockProductsService()
        {
            var mockProductsService = new Mock<IProductsService>();

            mockProductsService
                .Setup(service => service.Get(
                    It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync(Products);
            mockProductsService
                .Setup(service => service.GetById(It.IsAny<int>()))
                .ReturnsAsync((int id) => Products.FirstOrDefault(product => product.Id == id)!);

            return mockProductsService;
        }

        // Finds the seed users by id or credentials; Post returns the user it was given.
        public Mock<IUsersService> CreateMockUsersService()
        {
            var mockUsersService = new Mock<IUsersService>();

            mockUsersService
                .Setup(service => service.GetById(It.IsAny<int>()))
                .ReturnsAsync((int id) => Users.FirstOrDefault(user => user.Id == id)!);
            mockUsersService
                .Setup(service => service.Login(It.IsAny<LoginUser>()))
                .ReturnsAsync((LoginUser loginUser) => Users.FirstOrDefault(user =>
                    user.Email == loginUser.Email && user.Password == loginUser.Password)!);
            mockUsersService
                .Setup(service => service.Post(It.IsAny<User>()))
                .ReturnsAsync((User user) => user);

            return mockUsersService;
        }

        // Unit tests

        public Mock<storeDBContext> CreateMockContext()
        {
            var mockContext = new Mock<storeDBContext>();
            mockContext.Setup(context => context.Users).ReturnsDbSet(Users.ToList());

            var mockUsers = Mock.Get(mockContext.Object.Users);
            foreach (var user in Users)
            {
                mockUsers.Setup(users => users.FindAsync(user.Id)).ReturnsAsync(user);
            }
            mockUsers.Setup(users => users.FindAsync(NonExistingId)).ReturnsAsync((User?)null);

            mockContext.Setup(context => context.Categories).ReturnsDbSet(Categories.ToList());
            mockContext.Setup(context => context.Products).ReturnsDbSet(Products.ToList());
            mockContext.Setup(context => context.Orders).ReturnsDbSet(Orders.ToList());
            mockContext.Setup(context => context.OrderItems).ReturnsDbSet(Orders.SelectMany(order => order.OrderItems).ToList());

            return mockContext;
        }

        // Finds the seed orders by id; Post returns the order it was given.
        public Mock<IOrdersRepository> CreateMockOrdersRepository()
        {
            var mockOrdersRepository = new Mock<IOrdersRepository>();

            mockOrdersRepository
                .Setup(repository => repository.GetById(It.IsAny<int>()))
                .ReturnsAsync((int id) => Orders.FirstOrDefault(order => order.Id == id)!);
            mockOrdersRepository
                .Setup(repository => repository.Post(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);

            return mockOrdersRepository;
        }

        public Mock<ICategoriesRepository> CreateMockCategoriesRepository()
        {
            var mockCategoriesRepository = new Mock<ICategoriesRepository>();
            mockCategoriesRepository.Setup(repository => repository.Get()).ReturnsAsync(Categories);
            return mockCategoriesRepository;
        }

        // Finds the seed products by id; Get returns all of them whatever the filters, so service tests check forwarding, not filtering.
        public Mock<IProductsRepository> CreateMockProductsRepository()
        {
            var mockProductsRepository = new Mock<IProductsRepository>();

            mockProductsRepository
                .Setup(repository => repository.Get(
                    It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<int?[]>()))
                .ReturnsAsync(Products);
            mockProductsRepository
                .Setup(repository => repository.GetById(It.IsAny<int>()))
                .ReturnsAsync((int id) => Products.FirstOrDefault(product => product.Id == id)!);

            return mockProductsRepository;
        }

        // Behaves like the repository over the seed users: finds them by id or credentials and reports their emails as taken.
        public Mock<IUsersRepository> CreateMockUsersRepository()
        {
            var mockUsersRepository = new Mock<IUsersRepository>();

            mockUsersRepository
                .Setup(repository => repository.GetById(It.IsAny<int>()))
                .ReturnsAsync((int id) => Users.FirstOrDefault(user => user.Id == id)!);
            mockUsersRepository
                .Setup(repository => repository.Login(It.IsAny<LoginUser>()))
                .ReturnsAsync((LoginUser loginUser) => Users.FirstOrDefault(user =>
                    user.Email == loginUser.Email && user.Password == loginUser.Password)!);
            mockUsersRepository
                .Setup(repository => repository.IsEmailExist(It.IsAny<string>(), It.IsAny<int>()))
                .ReturnsAsync((string email, int id) => Users.Any(user => user.Email == email && user.Id != id));
            mockUsersRepository
                .Setup(repository => repository.Post(It.IsAny<User>()))
                .ReturnsAsync((User user) => user);

            return mockUsersRepository;
        }

        // Integration tests

        // The transaction is never committed: disposing the context rolls back everything the test wrote.
        public async Task<storeDBContext> CreateTestDbContextInTransactionAsync()
        {
            await _testDatabaseCreation.Value;
            var dbContext = CreateTestDbContext();
            await dbContext.Database.BeginTransactionAsync();
            return dbContext;
        }

        // Saves a fresh copy of the seed categories and products; the returned catalog holds the ids SQL Server assigned.
        public static async Task<Catalog> SeedCatalogAsync(storeDBContext dbContext)
        {
            var catalog = CreateCatalog(withIds: false);
            await dbContext.Products.AddRangeAsync(catalog.Products);
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();
            return catalog;
        }

        public static async Task<User> SeedUserAsync(storeDBContext dbContext, string email = "buyer@example.com")
        {
            var user = CreateUser(email: email);
            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();
            return user;
        }

        private storeDBContext CreateTestDbContext() =>
            new(new DbContextOptionsBuilder<storeDBContext>().UseSqlServer(TestDatabaseConnectionString).Options);

        private async Task RecreateTestDatabaseAsync()
        {
            await using var dbContext = CreateTestDbContext();
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.EnsureCreatedAsync();
        }

        public Task InitializeAsync() => Task.CompletedTask;

        public async Task DisposeAsync()
        {
            if (!_testDatabaseCreation.IsValueCreated)
            {
                return;
            }

            await using var dbContext = CreateTestDbContext();
            await dbContext.Database.EnsureDeletedAsync();
        }
    }

    public record Catalog(
        Category Dairy,
        Category Bakery,
        Product Milk,              // Dairy,   6, "fresh milk"
        Product ChocolateMilk,     // Dairy,  15, "sweet drink"
        Product Cheese,            // Dairy,  25, "yellow cheese"
        Product Bread,             // Bakery, 12, "fresh bread"
        Product ChocolateCake)     // Bakery, 40, "sweet cake"
    {
        public IReadOnlyList<Category> Categories => [Dairy, Bakery];
        public IReadOnlyList<Product> Products => [Milk, ChocolateMilk, Cheese, Bread, ChocolateCake];
    }

    [CollectionDefinition(Name)]
    public class TestCollection : ICollectionFixture<TestFixture>
    {
        public const string Name = "Tests";
    }
}
