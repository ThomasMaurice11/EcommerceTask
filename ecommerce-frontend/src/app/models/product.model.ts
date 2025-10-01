export interface Product {
  id: number;
  category: string;
  productCode: string;
  name: string;
  imagePath?: string;
  price: number;
  minimumQuantity: number;
  discountRate: number;
  createdAt: Date;
  updatedAt: Date;
}

export interface CreateProductDto {
  category: string;
  productCode: string;
  name: string;
  price: number;
  minimumQuantity: number;
  discountRate: number;
}

export interface UpdateProductDto {
  category?: string;
  productCode?: string;
  name?: string;
  price?: number;
  minimumQuantity?: number;
  discountRate?: number;
}