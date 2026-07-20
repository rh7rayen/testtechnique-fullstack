import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Livraison } from '../../models/livraison';
import { LivraisonService } from '../../services/livraison';
import { Client } from '../../models/client';
import { ClientService } from '../../services/client';

@Component({
  selector: 'app-livraison-management',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './livraison-management.html',
  styleUrl: './livraison-management.css',
})
export class LivraisonManagement implements OnInit {

  livraisons: Livraison[] = [];
  clients: Client[] = [];
  selectedLivraison: Livraison = this.getEmptyLivraison();
  isEditMode = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private livraisonService: LivraisonService,
    private clientService: ClientService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadLivraisons();
    this.loadClients();
  }

  loadLivraisons(): void {
    this.livraisonService.getAllLivraisons().subscribe({
      next: (data) => {
        this.livraisons = data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors du chargement des livraisons.';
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

  onAddNew(): void {
    this.isEditMode = false;
    this.selectedLivraison = this.getEmptyLivraison();
  }

  onEdit(livraison: Livraison): void {
    this.isEditMode = true;
    this.selectedLivraison = { ...livraison };
  }

  onSubmit(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.isEditMode && this.selectedLivraison.id) {
      this.livraisonService.updateLivraison(this.selectedLivraison.id, this.selectedLivraison).subscribe({
        next: () => {
          this.successMessage = 'Livraison modifiée avec succès.';
          this.loadLivraisons();
          this.onAddNew();
          this.cdr.detectChanges();
        },
        error: () => {
          this.errorMessage = 'Erreur lors de la modification de la livraison.';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.livraisonService.createLivraison(this.selectedLivraison).subscribe({
        next: () => {
          this.successMessage = 'Livraison ajoutée avec succès.';
          this.loadLivraisons();
          this.onAddNew();
          this.cdr.detectChanges();
        },
        error: () => {
          this.errorMessage = 'Erreur lors de la création de la livraison.';
          this.cdr.detectChanges();
        }
      });
    }
  }

  onDelete(id?: number): void {
    if (!id) return;
    if (!confirm('Voulez-vous vraiment supprimer cette livraison ?')) return;

    this.livraisonService.deleteLivraison(id).subscribe({
      next: () => {
        this.successMessage = 'Livraison supprimée avec succès.';
        this.loadLivraisons();
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors de la suppression de la livraison.';
        this.cdr.detectChanges();
      }
    });
  }

  onCancel(): void {
    this.onAddNew();
  }

  private getEmptyLivraison(): Livraison {
    return {
      libelle: '',
      rue: '',
      ville: '',
      codePostal: '',
      pays: '',
      estPrincipale: false,
      clientId: 0
    };
  }
}