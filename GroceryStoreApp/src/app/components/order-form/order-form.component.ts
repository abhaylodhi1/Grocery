import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { CartService, CartItem } from '../../services/cart.service';
import { OrderService } from '../../services/order.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-order-form',
  templateUrl: './order-form.component.html',
  styleUrls: ['./order-form.component.scss']
})
export class OrderFormComponent implements OnInit {
  orderForm!: FormGroup;
  cartItems: CartItem[] = [];
  totalAmount = 0;
  submitted = false;
  loading = false;
  error = '';

  constructor(
    private formBuilder: FormBuilder,
    private cartService: CartService,
    private orderService: OrderService,
    private snackBar: MatSnackBar,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initializeForm();
    this.loadCartItems();
  }

  initializeForm(): void {
    this.orderForm = this.formBuilder.group({
      customerName: ['', [Validators.required, Validators.minLength(2)]]
    });
  }

  loadCartItems(): void {
    this.cartItems = this.cartService.getCartItems();
    this.totalAmount = this.cartService.getCartTotal();

    if (this.cartItems.length === 0) {
      this.snackBar.open('Cart is empty. Please add items before placing an order.', 'Close', { duration: 3000 });
      this.router.navigate(['/products']);
    }
  }

  get f(): any { return this.orderForm.controls; }

  onSubmit(): void {
    this.submitted = true;

    if (this.orderForm.invalid || this.cartItems.length === 0) {
      return;
    }

    this.loading = true;
    this.error = '';

    const orderData = {
      customerName: this.f.customerName.value,
      orderItems: this.cartItems.map(item => ({
        productId: item.productId,
        quantity: item.quantity
      }))
    };

    this.orderService.createOrder(orderData).subscribe(
      (response: any) => {
        this.loading = false;
        this.snackBar.open('Order placed successfully!', 'Close', { duration: 3000 });
        this.cartService.clearCart();
        this.router.navigate(['/order-history']);
      },
      (error: any) => {
        this.loading = false;
        this.error = error?.error?.message || 'Failed to place order';
        this.snackBar.open(this.error, 'Close', { duration: 3000 });
      }
    );
  }

  goBackToCart(): void {
    this.router.navigate(['/cart']);
  }
}
