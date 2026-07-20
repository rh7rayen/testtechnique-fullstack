import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Product } from '../../models/product';
import { ProductService } from '../../services/product';

@Component({
  selector: 'app-product-management',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './product-management.html',
  styleUrl: './product-management.css'
})
export class ProductManagementComponent implements OnInit {

  products: Product[] = [];
  selectedProduct: Product = this.getEmptyProduct();
  isEditMode = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private productService: ProductService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.productService.getAllProducts().subscribe({
      next: (data) => {
console.log(data);


this.products = data;

        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors du chargement des produits.';
        this.cdr.detectChanges();
      }
    });
  }

  onAddNew(): void {
    this.isEditMode = false;
    this.selectedProduct = this.getEmptyProduct();
  }

  onEdit(product: Product): void {
    this.isEditMode = true;
    this.selectedProduct = { ...product };
  }

  onSubmit(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.isEditMode && this.selectedProduct.id) {
      this.productService.updateProduct(this.selectedProduct.id, this.selectedProduct).subscribe({
        next: () => {
          this.successMessage = 'Produit modifié avec succès.';
          this.loadProducts();
          this.onAddNew();
          this.cdr.detectChanges();
        },
        error: () => {
          this.errorMessage = 'Erreur lors de la modification du produit.';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.productService.createProduct(this.selectedProduct).subscribe({
        next: () => {
          
          this.successMessage = 'Produit ajouté avec succès.';
          this.loadProducts();
          this.onAddNew();
          this.cdr.detectChanges();
          
        },
        error: () => {
          this.errorMessage = 'Erreur lors de la création du produit.';
          this.cdr.detectChanges();
        }
      });
    }
  }
isFirstOccurrence(product: Product): boolean {
  return this.products.findIndex(
    p => p.nomProduit === product.nomProduit
  ) === this.products.indexOf(product);
}
  onDelete(id?: number): void {
    if (!id) return;
    if (!confirm('Voulez-vous vraiment supprimer ce produit ?')) return;

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.successMessage = 'Produit supprimé avec succès.';
        this.loadProducts();
        this.cdr.detectChanges();
      },
      error: () => {
        this.errorMessage = 'Erreur lors de la suppression du produit.';
        this.cdr.detectChanges();
      }
    });
  }

  onCancel(): void {
    this.onAddNew();
  }

  private getEmptyProduct(): Product {
    return {
      reference: '',
      nomProduit: '',
      description: '',
      prixUnitaireHT: 0,
      quantiteEnStock: 0
    };
  }
}