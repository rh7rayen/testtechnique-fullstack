import { Client } from './client';

export interface Livraison {
  id?: number;
  libelle: string;
  rue: string;
  ville: string;
  codePostal: string;
  pays: string;
  estPrincipale: boolean;
  clientId: number;
  client?: Client;
  dateCreation?: string;
}