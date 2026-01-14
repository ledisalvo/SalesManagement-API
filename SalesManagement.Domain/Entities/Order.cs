using SalesManagement.Domain.Enums;
using SalesManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesManagement.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; }
        public Guid CustomerId { get; }
        public DateTime CreatedAt { get; }
        public OrderStatus Status { get; private set; }
        private readonly List<OrderItem> _items = new();

        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        public decimal TotalAmount { get; private set; }

        public Order(Guid customerId)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId;
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatus.Pending;
        }

        public void AddItem(Guid productId, int quantity, decimal unitPrice)
        {
            if (Status != OrderStatus.Pending)
                throw new DomainException("Cannot modify order unless it is pending");

            _items.Add(new OrderItem(productId, quantity, unitPrice));
        }

        public void CalculateTotal()
        {
            TotalAmount = _items.Sum(i => i.GetTotal());
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            if (!IsValidTransition(Status, newStatus))
                throw new DomainException(
                    $"Invalid status transition from {Status} to {newStatus}");

            Status = newStatus;
        }

        private static bool IsValidTransition(OrderStatus current, OrderStatus next)
        {
            return (current, next) switch
            {
                (OrderStatus.Pending, OrderStatus.Paid) => true,
                (OrderStatus.Paid, OrderStatus.Shipped) => true,
                (OrderStatus.Shipped, OrderStatus.Delivered) => true,
                (_, OrderStatus.Cancelled) => true,
                _ => false
            };
        }
    }


}
