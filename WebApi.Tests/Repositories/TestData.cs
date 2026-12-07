using Entities;

namespace WebApi.Tests.Repositories
{
    // Builds valid entities without ids, because SQL Server generates them.
    public static class TestData
    {
        public static Category Category(string name = "swimming") =>
            new() { CategoryName = name };

        public static Product Product(Category category, string name = "snorkel", decimal price = 52m, string description = "diving snorkel") =>
            new() { Category = category, ProductName = name, Price = price, Description = description, ImageName = $"{name}.png" };

        public static User User(string email = "efrat@test.com", string password = "Str0ng!Passw0rd") =>
            new() { Email = email, FirstName = "Efrat", LastName = "Medan", Password = password };

        public static Order Order(User user, params (Product Product, int Quantity)[] items) =>
            new()
            {
                User = user,
                Date = new DateOnly(2026, 12, 5),
                OrderSum = items.Sum(item => item.Product.Price * item.Quantity),
                OrderItems = items.Select(item => new OrderItem { Product = item.Product, Quantity = item.Quantity }).ToList()
            };
    }
}
