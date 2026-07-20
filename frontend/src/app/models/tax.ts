export enum TypeTaxe {
  Pourcentage = 0,
  MontantFixe = 1
}

export interface Tax {
  id?: number;
  libelle: string;
  type: TypeTaxe;
  valeur: number;
  etat: boolean;
}