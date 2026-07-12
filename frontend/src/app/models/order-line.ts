import { Product } from './product';

export interface OrderLine {
  id?: number;
  orderId?: number;
  productId: number;
  product?: Product;
  quantite: number;
  prixUnitaire?: number;
  totalLigne?: number;
}

export interface OrderLineInput {
  productId: number;
  quantite: number;
}