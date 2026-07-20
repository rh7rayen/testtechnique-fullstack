import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Livraison } from '../models/livraison';

@Injectable({
  providedIn: 'root'
})
export class LivraisonService {

  private apiUrl = 'https://localhost:7069/api/livraison';

  constructor(private http: HttpClient) { }

  // 1. Récupérer la liste de toutes les livraisons
  getAllLivraisons(): Observable<Livraison[]> {
    return this.http.get<Livraison[]>(this.apiUrl);
  }

  // 2. Récupérer une livraison par son Id
  getLivraisonById(id: number): Observable<Livraison> {
    return this.http.get<Livraison>(`${this.apiUrl}/${id}`);
  }

  // 3. Créer une nouvelle livraison
  createLivraison(livraison: Livraison): Observable<Livraison> {
    return this.http.post<Livraison>(this.apiUrl, livraison);
  }

  // 4. Modifier une livraison existante
  updateLivraison(id: number, livraison: Livraison): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, livraison);
  }

  // 5. Supprimer une livraison
  deleteLivraison(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}