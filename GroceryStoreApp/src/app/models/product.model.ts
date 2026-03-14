export interface Product {
  productId: number;
  name: string;
  category: string;
  price: number;
  stockQuantity: number;
}

export interface CartItem {
  product: Product;
  quantity: number;
  subtotal: number;
}
