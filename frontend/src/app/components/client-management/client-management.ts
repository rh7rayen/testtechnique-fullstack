import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Client } from '../../models/client';
import { ClientService } from '../../services/client';

@Component({
  selector: 'app-client-management',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './client-management.html',
  styleUrl: './client-management.css'
})
export class ClientManagementComponent implements OnInit {

  clients: Client[] = [];
  selectedClient: Client = this.getEmptyClient();
  isEditMode = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private clientService: ClientService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadClients();
  }

  loadClients(): void {
    this.clientService.getAllClients().subscribe({
      next: (data) => {
        this.clients = data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors du chargement des clients.';
        this.cdr.detectChanges();
      }
    });
  }

  onAddNew(): void {
    this.isEditMode = false;
    this.selectedClient = this.getEmptyClient();
  }

  onEdit(client: Client): void {
    this.isEditMode = true;
    this.selectedClient = { ...client };
  }

  onSubmit(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.isEditMode && this.selectedClient.id) {
      this.clientService.updateClient(this.selectedClient.id, this.selectedClient).subscribe({
        next: () => {
          this.successMessage = 'Client modifié avec succès.';
          this.loadClients();
          this.onAddNew();
          this.cdr.detectChanges();
        },
        error: () => {
          this.errorMessage = 'Erreur lors de la modification du client.';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.clientService.createClient(this.selectedClient).subscribe({
        next: () => {
          this.successMessage = 'Client ajouté avec succès.';
          this.loadClients();
          this.onAddNew();
          this.cdr.detectChanges();
        },
        error: () => {
          this.errorMessage = 'Erreur lors de la création du client.';
          this.cdr.detectChanges();
        }
      });
    }
  }

  onDelete(id?: number): void {
    if (!id) return;
    if (!confirm('Voulez-vous vraiment supprimer ce client ?')) return;

    this.clientService.deleteClient(id).subscribe({
      next: () => {
        this.successMessage = 'Client supprimé avec succès.';
        this.loadClients();
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors de la suppression du client.';
        this.cdr.detectChanges();
      }
    });
  }

  onCancel(): void {
    this.onAddNew();
  }

  private getEmptyClient(): Client {
    return {
      nom: '',
      prenomOuRaisonSociale: '',
      email: '',
      telephone: '',
      adresse: ''
    };
  }
}