export enum TypeRemise {
  Pourcentage = 0,
  MontantFixe = 1
}

export interface Discount {
  id?: number;
  libelle: string;
  type: TypeRemise;
  valeur: number;
  etat: boolean;
}