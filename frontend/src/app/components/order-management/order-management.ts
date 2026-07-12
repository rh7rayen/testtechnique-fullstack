import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Order, OrderInput } from '../../models/order';
import { OrderLineInput } from '../../models/order-line';
import { Client } from '../../models/client';
import { Product } from '../../models/product';
import { OrderService } from '../../services/order';
import { ClientService } from '../../services/client';
import { ProductService } from '../../services/product';

@Component({
  selector: 'app-order-management',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './order-management.html',
  styleUrl: './order-management.css'
})
export class OrderManagementComponent implements OnInit {

  orders: Order[] = [];
  clients: Client[] = [];
  products: Product[] = [];

  errorMessage = '';
  successMessage = '';

  // Formulaire de nouvelle commande
  newOrder: OrderInput = this.getEmptyOrder();

  constructor(
    private orderService: OrderService,
    private clientService: ClientService,
    private productService: ProductService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadOrders();
    this.loadClients();
    this.loadProducts();
  }

  loadOrders(): void {
    this.orderService.getAllOrders().subscribe({
      next: (data) => {
        this.orders = data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors du chargement des commandes.';
        this.cdr.detectChanges();
      }
    });
  }

  loadClients(): void {
    this.clientService.getAllClients().subscribe({
      next: (data) => {
        this.clients = data;
        this.cdr.detectChanges();
      }
    });
  }

  loadProducts(): void {
    this.productService.getAllProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.cdr.detectChanges();
      }
    });
  }

  // Ajouter une ligne vide au formulaire de commande
  addLine(): void {
    this.newOrder.orderLines.push({ productId: 0, quantite: 1 });
  }

  // Retirer une ligne du formulaire
  removeLine(index: number): void {
    this.newOrder.orderLines.splice(index, 1);
  }

  onSubmit(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.newOrder.clientId) {
      this.errorMessage = 'Veuillez sélectionner un client.';
      this.cdr.detectChanges();
      return;
    }

    if (this.newOrder.orderLines.length === 0) {
      this.errorMessage = 'Ajoutez au moins une ligne de produit.';
      this.cdr.detectChanges();
      return;
    }

    this.orderService.createOrder(this.newOrder).subscribe({
      next: () => {
        this.successMessage = 'Commande créée avec succès.';
        this.loadOrders();
        this.newOrder = this.getEmptyOrder();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.errorMessage = err?.error?.message || 'Erreur lors de la création de la commande.';
        this.cdr.detectChanges();
      }
    });
  }

  onValidate(id?: number): void {
    if (!id) return;
    if (!confirm('Confirmer la validation de cette commande ? Le stock sera mis à jour.')) return;

    this.orderService.validateOrder(id).subscribe({
      next: () => {
        this.successMessage = 'Commande validée avec succès.';
        this.loadOrders();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.errorMessage = err?.error?.message || 'Erreur lors de la validation.';
        this.cdr.detectChanges();
      }
    });
  }

  onDelete(id?: number): void {
    if (!id) return;
    if (!confirm('Voulez-vous vraiment supprimer cette commande ?')) return;

    this.orderService.deleteOrder(id).subscribe({
      next: () => {
        this.successMessage = 'Commande supprimée avec succès.';
        this.loadOrders();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.errorMessage = err?.error?.message || 'Erreur lors de la suppression.';
        this.cdr.detectChanges();
      }
    });
  }

  onCancel(): void {
    this.newOrder = this.getEmptyOrder();
  }

  private getEmptyOrder(): OrderInput {
    return {
      numeroCommande: '',
      clientId: 0,
      orderLines: []
    };
  }
}