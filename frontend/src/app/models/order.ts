import { Client } from './client';
import { OrderLine, OrderLineInput } from './order-line';

// Utilisé pour l'affichage (retourné par l'API)
export interface Order {
  id?: number;
  numeroCommande: string;
  dateCommande?: string;
  statut: string;
  totalHT: number;
  totalTTC: number;
  clientId: number;
  client?: Client;
  orderLines: OrderLine[];
}

export interface OrderInput {
  numeroCommande: string;
  clientId: number;
  orderLines: OrderLineInput[];
}