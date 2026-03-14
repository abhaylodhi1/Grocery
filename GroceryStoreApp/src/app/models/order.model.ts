export interface Order {
  orderId: number;
  customerName: string;
  orderDate: Date;
  totalAmount: number;
  items: OrderItem[];
}

export interface OrderItem {
  orderItemId: number;
  orderId: number;
  productId: number;
  quantity: number;
  subtotal: number;
}

export interface CreateOrderRequest {
  customerName: string;
  items: CreateOrderItem[];
}

export interface CreateOrderItem {
  productId: number;
  quantity: number;
}
