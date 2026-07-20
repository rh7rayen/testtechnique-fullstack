import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Tax } from '../models/tax';

@Injectable({
  providedIn: 'root'
})
export class TaxService {

  private apiUrl = 'https://localhost:7069/api/taxes';

  constructor(private http: HttpClient) { }

  getAllTaxes(): Observable<Tax[]> {
    return this.http.get<Tax[]>(this.apiUrl);
  }

  getTaxById(id: number): Observable<Tax> {
    return this.http.get<Tax>(`${this.apiUrl}/${id}`);
  }

  createTax(tax: Tax): Observable<Tax> {
    return this.http.post<Tax>(this.apiUrl, tax);
  }

  updateTax(id: number, tax: Tax): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, tax);
  }

  deleteTax(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}