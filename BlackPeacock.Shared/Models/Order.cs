using System.ComponentModel.DataAnnotations;

namespace BlackPeacock.Shared.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        [Required]
        public string CustomerName { get; set; } = string.Empty;
        [Required]
        public string CustomerEmail { get; set; } = string.Empty;
        [Required]
        public string ShippingAddress { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string PayPalTransactionId { get; set; } = string.Empty;
        public bool IsShipped { get; set; } = false;
        public List<OrderItem> Items { get; set; } = new();
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty; // Snapshot
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}