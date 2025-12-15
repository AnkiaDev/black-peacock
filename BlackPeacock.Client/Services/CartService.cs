using BlackPeacock.Shared.Models;

namespace BlackPeacock.Client.Services
{
    public class CartService
    {
        // Simple in-memory cart for demo. Use LocalStorage for persistence.
        public List<OrderItem> Items { get; private set; } = new();

        public event Action OnChange;

        public void AddToCart(Product product)
        {
            var existing = Items.FirstOrDefault(i => i.ProductId == product.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Title,
                    UnitPrice = product.Price,
                    Quantity = 1
                });
            }
            OnChange?.Invoke();
        }

        public void RemoveFromCart(OrderItem item)
        {
            Items.Remove(item);
            OnChange?.Invoke();
        }

        public void Clear()
        {
            Items.Clear();
            OnChange?.Invoke();
        }

        public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
    }
}