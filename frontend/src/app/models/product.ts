export interface Product {
  id?: number;
  reference: string;
  nomProduit: string;
  description: string;
  prixUnitaireHT: number;
  quantiteEnStock: number;
  dateCreation?: string;
}