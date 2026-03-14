namespace GroceryStoreAPI.DTOs
{
    public class CreateOrderDTO
    {
        public string CustomerName { get; set; }
        public List<OrderItemInputDTO> OrderItems { get; set; } = new List<OrderItemInputDTO>();
    }

    public class OrderItemInputDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
