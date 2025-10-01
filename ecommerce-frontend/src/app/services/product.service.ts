import { Injectable } from '@angular/core';
import { Observable, BehaviorSubject } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { ApiService } from './api.service';
import { Product, CreateProductDto, UpdateProductDto } from '../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private productsSubject = new BehaviorSubject<Product[]>([]);
  public products$ = this.productsSubject.asObservable();

  constructor(private apiService: ApiService) { }

  getAllProducts(): Observable<Product[]> {
    return this.apiService.get<Product[]>('/products').pipe(
      map(products => {
        this.productsSubject.next(products);
        return products;
      }),
      catchError(error => {
        console.error('Error fetching products:', error);
        throw error;
      })
    );
  }

  getProductById(id: number): Observable<Product> {
    return this.apiService.get<Product>(`/products/${id}`).pipe(
      catchError(error => {
        console.error('Error fetching product:', error);
        throw error;
      })
    );
  }

  getProductByCode(productCode: string): Observable<Product> {
    return this.apiService.get<Product>(`/products/code/${productCode}`).pipe(
      catchError(error => {
        console.error('Error fetching product by code:', error);
        throw error;
      })
    );
  }

  getProductsByCategory(category: string): Observable<Product[]> {
    return this.apiService.get<Product[]>(`/products/category/${category}`).pipe(
      catchError(error => {
        console.error('Error fetching products by category:', error);
        throw error;
      })
    );
  }

  createProduct(createProductDto: CreateProductDto): Observable<Product> {
    return this.apiService.post<Product>('/products', createProductDto).pipe(
      map(product => {
        const currentProducts = this.productsSubject.value;
        this.productsSubject.next([...currentProducts, product]);
        return product;
      }),
      catchError(error => {
        console.error('Error creating product:', error);
        throw error;
      })
    );
  }

  updateProduct(id: number, updateProductDto: UpdateProductDto): Observable<Product> {
    return this.apiService.put<Product>(`/products/${id}`, updateProductDto).pipe(
      map(updatedProduct => {
        const currentProducts = this.productsSubject.value;
        const index = currentProducts.findIndex(p => p.id === id);
        if (index !== -1) {
          currentProducts[index] = updatedProduct;
          this.productsSubject.next([...currentProducts]);
        }
        return updatedProduct;
      }),
      catchError(error => {
        console.error('Error updating product:', error);
        throw error;
      })
    );
  }

  deleteProduct(id: number): Observable<any> {
    return this.apiService.delete(`/products/${id}`).pipe(
      map(() => {
        const currentProducts = this.productsSubject.value;
        const filteredProducts = currentProducts.filter(p => p.id !== id);
        this.productsSubject.next(filteredProducts);
        return {};
      }),
      catchError(error => {
        console.error('Error deleting product:', error);
        throw error;
      })
    );
  }

  uploadProductImage(id: number, image: File): Observable<any> {
    const formData = new FormData();
    formData.append('image', image);
    
    return this.apiService.postFormData(`/products/${id}/image`, formData).pipe(
      catchError(error => {
        console.error('Error uploading product image:', error);
        throw error;
      })
    );
  }

  deleteProductImage(id: number): Observable<any> {
    return this.apiService.delete(`/products/${id}/image`).pipe(
      catchError(error => {
        console.error('Error deleting product image:', error);
        throw error;
      })
    );
  }

  getCategories(): Observable<string[]> {
    return this.products$.pipe(
      map(products => {
        const categories = [...new Set(products.map(p => p.category))];
        return categories.sort();
      })
    );
  }

  searchProducts(searchTerm: string): Observable<Product[]> {
    return this.products$.pipe(
      map(products => {
        if (!searchTerm) return products;
        
        const term = searchTerm.toLowerCase();
        return products.filter(product => 
          product.name.toLowerCase().includes(term) ||
          product.category.toLowerCase().includes(term) ||
          product.productCode.toLowerCase().includes(term)
        );
      })
    );
  }
}

