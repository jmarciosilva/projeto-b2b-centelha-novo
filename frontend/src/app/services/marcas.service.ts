import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { Marca, SalvarMarcaRequest } from '../models/marca.model';

@Injectable({
  providedIn: 'root'
})
export class MarcasService {
  private readonly apiUrl = 'http://localhost:5003/api/marcas';

  constructor(private readonly http: HttpClient) {}

  listar(): Observable<Marca[]> {
    return this.http.get<Marca[]>(this.apiUrl);
  }

  criar(request: SalvarMarcaRequest): Observable<Marca> {
    return this.http.post<Marca>(this.apiUrl, request);
  }

  atualizar(id: string, request: SalvarMarcaRequest): Observable<Marca> {
    return this.http.put<Marca>(`${this.apiUrl}/${id}`, request);
  }

  excluir(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
