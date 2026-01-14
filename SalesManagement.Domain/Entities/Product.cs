using SalesManagement.Domain.Exceptions;

namespace SalesManagement.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; }
        public string Name { get; }
        public decimal Price { get; }
        public int StockQuantity { get; private set; }

        public Product(Guid id, string name, decimal price, int stockQuantity)
        {
            if (stockQuantity < 0)
                throw new DomainException("Stock cannot be negative");

            Id = id;
            Name = name;
            Price = price;
            StockQuantity = stockQuantity;
        }

        public void DecreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            if (StockQuantity < quantity)
                throw new DomainException("Insufficient stock");

            StockQuantity -= quantity;
        }
    }

}
