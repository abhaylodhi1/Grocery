import { Component, OnInit } from '@angular/core';
import { ProductService, Product } from '../../services/product.service';
import { CartService } from '../../services/cart.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.scss']
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  filteredProducts: Product[] = [];
  loading = false;
  error = '';
  searchQuery = '';
  selectedCategory = '';
  categories: string[] = [];
  selectedQuantities: { [key: number]: number } = {};

  constructor(
    private productService: ProductService,
    private cartService: CartService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.productService.getAllProducts().subscribe(
      (data: Product[]) => {
        this.products = data;
        this.filteredProducts = data;
        this.extractCategories();
        this.loading = false;
      },
      (error: any) => {
        this.error = 'Failed to load products';
        this.loading = false;
      }
    );
  }

  extractCategories(): void {
    const cats = new Set(this.products.map(p => p.category));
    this.categories = Array.from(cats).sort();
  }

  onSearch(): void {
    if (this.searchQuery.trim()) {
      this.productService.searchProducts(this.searchQuery).subscribe(
        (data: Product[]) => {
          this.filteredProducts = data;
        }
      );
    } else {
      this.applyFilters();
    }
  }

  onCategoryChange(): void {
    this.applyFilters();
  }

  applyFilters(): void {
    if (this.selectedCategory) {
      this.filteredProducts = this.products.filter(p => p.category === this.selectedCategory);
    } else {
      this.filteredProducts = [...this.products];
    }
  }

  getQuantityOptions(product: Product): number[] {
    return Array.from({ length: Math.min(product.stockQuantity, 10) }, (_, i) => i + 1);
  }

  addToCart(product: Product): void {
    const quantity = this.selectedQuantities[product.productId] || 1;
    
    if (quantity <= 0) {
      this.snackBar.open('Please select a valid quantity', 'Close', { duration: 2000 });
      return;
    }

    if (quantity > product.stockQuantity) {
      this.snackBar.open('Not enough stock available', 'Close', { duration: 2000 });
      return;
    }

    this.cartService.addToCart(product.productId, product.name, product.price, quantity);
    this.snackBar.open(`${product.name} added to cart!`, 'Close', { duration: 2000 });
    this.selectedQuantities[product.productId] = 1;
  }

  resetSearch(): void {
    this.searchQuery = '';
    this.selectedCategory = '';
    this.filteredProducts = [...this.products];
  }
}
