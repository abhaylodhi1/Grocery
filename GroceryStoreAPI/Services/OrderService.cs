using GroceryStoreAPI.DTOs;
using GroceryStoreAPI.Models;
using GroceryStoreAPI.Repositories;

namespace GroceryStoreAPI.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDTO>> GetAllOrdersAsync();
        Task<OrderDTO> GetOrderByIdAsync(int id);
        Task<OrderDTO> CreateOrderAsync(CreateOrderDTO createOrderDTO);
        Task DeleteOrderAsync(int id);
    }

    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<OrderDTO>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Select(o => MapToOrderDTO(o));
        }

        public async Task<OrderDTO> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return null;

            return MapToOrderDTO(order);
        }

        public async Task<OrderDTO> CreateOrderAsync(CreateOrderDTO createOrderDTO)
        {
            if (string.IsNullOrWhiteSpace(createOrderDTO.CustomerName))
                throw new ArgumentException("Customer name is required");

            if (createOrderDTO.OrderItems == null || !createOrderDTO.OrderItems.Any())
                throw new ArgumentException("Order must contain at least one item");

            var order = new Order
            {
                CustomerName = createOrderDTO.CustomerName,
                OrderDate = DateTime.Now,
                OrderItems = new List<OrderItem>()
            };

            decimal totalAmount = 0;

            foreach (var itemInput in createOrderDTO.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(itemInput.ProductId);
                if (product == null)
                    throw new ArgumentException($"Product with ID {itemInput.ProductId} not found");

                if (product.StockQuantity < itemInput.Quantity)
                    throw new ArgumentException($"Not enough stock for product {product.Name}. Available: {product.StockQuantity}, Requested: {itemInput.Quantity}");

                var subtotal = product.Price * itemInput.Quantity;
                totalAmount += subtotal;

                var orderItem = new OrderItem
                {
                    ProductId = itemInput.ProductId,
                    Quantity = itemInput.Quantity,
                    Subtotal = subtotal
                };

                order.OrderItems.Add(orderItem);

                // Reduce stock quantity
                product.StockQuantity -= itemInput.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            order.TotalAmount = totalAmount;

            var createdOrder = await _orderRepository.AddAsync(order);
            return MapToOrderDTO(createdOrder);
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order != null)
            {
                // Restore product stock when order is deleted
                foreach (var item in order.OrderItems)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                        await _productRepository.UpdateAsync(product);
                    }
                }

                await _orderRepository.DeleteAsync(id);
            }
        }

        private OrderDTO MapToOrderDTO(Order order)
        {
            return new OrderDTO
            {
                OrderId = order.OrderId,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                OrderItems = order.OrderItems.Select(oi => new OrderItemDTO
                {
                    OrderItemId = oi.OrderItemId,
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    Subtotal = oi.Subtotal
                }).ToList()
            };
        }
    }
}
