import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Tax, TypeTaxe } from '../../models/tax';
import { TaxService } from '../../services/tax';

@Component({
  selector: 'app-tax-management',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './tax-management.html',
  styleUrl: './tax-management.css'
})
export class TaxManagementComponent implements OnInit {

  taxes: Tax[] = [];
  selectedTax: Tax = this.getEmptyTax();
  isEditMode = false;
  errorMessage = '';
  successMessage = '';

  typeOptions = [
    { value: TypeTaxe.Pourcentage, label: 'Pourcentage' },
    { value: TypeTaxe.MontantFixe, label: 'Montant fixe' }
  ];

  constructor(
    private taxService: TaxService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadTaxes();
  }

  loadTaxes(): void {
    this.taxService.getAllTaxes().subscribe({
      next: (data) => {
        this.taxes = data;
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors du chargement des taxes.';
        this.cdr.detectChanges();
      }
    });
  }

  onAddNew(): void {
    this.isEditMode = false;
    this.selectedTax = this.getEmptyTax();
  }

  onEdit(tax: Tax): void {
    this.isEditMode = true;
    this.selectedTax = { ...tax };
  }

  onSubmit(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.selectedTax.type = Number(this.selectedTax.type);
    this.selectedTax.valeur = Number(this.selectedTax.valeur);

    if (this.isEditMode && this.selectedTax.id) {
      this.taxService.updateTax(this.selectedTax.id, this.selectedTax).subscribe({
        next: () => {
          this.successMessage = 'Taxe modifiée avec succès.';
          this.loadTaxes();
          this.onAddNew();
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.errorMessage = err?.error?.message || 'Erreur lors de la modification de la taxe.';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.taxService.createTax(this.selectedTax).subscribe({
        next: () => {
          this.successMessage = 'Taxe ajoutée avec succès.';
          this.loadTaxes();
          this.onAddNew();
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.errorMessage = err?.error?.message || 'Erreur lors de la création de la taxe.';
          this.cdr.detectChanges();
        }
      });
    }
  }

  onDelete(id?: number): void {
    if (!id) return;
    if (!confirm('Voulez-vous vraiment supprimer cette taxe ?')) return;

    this.taxService.deleteTax(id).subscribe({
      next: () => {
        this.successMessage = 'Taxe supprimée avec succès.';
        this.loadTaxes();
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors de la suppression de la taxe.';
        this.cdr.detectChanges();
      }
    });
  }

  onCancel(): void {
    this.onAddNew();
  }

  getTypeLabel(type: TypeTaxe): string {
    return type === TypeTaxe.Pourcentage ? 'Pourcentage' : 'Montant fixe';
  }

  private getEmptyTax(): Tax {
    return {
      libelle: '',
      type: TypeTaxe.Pourcentage,
      valeur: 0,
      etat: true
    };
  }
}