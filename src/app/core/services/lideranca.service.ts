import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MembroLideranca } from '../models/models';

@Injectable({ providedIn: 'root' })
export class LiderancaService {
  private base = `${environment.apiUrl}/lideranca`;

  constructor(private http: HttpClient) {}

  listar(): Observable<MembroLideranca[]> {
    return this.http.get<MembroLideranca[]>(this.base);
  }

  obterPorId(id: string): Observable<MembroLideranca> {
    return this.http.get<MembroLideranca>(`${this.base}/${id}`);
  }
}
