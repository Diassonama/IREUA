import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Evento } from '../models/models';

@Injectable({ providedIn: 'root' })
export class EventosService {
  private base = `${environment.apiUrl}/eventos`;

  constructor(private http: HttpClient) {}

  proximos(quantidade = 4): Observable<Evento[]> {
    const params = new HttpParams().set('quantidade', quantidade);
    return this.http.get<Evento[]>(`${this.base}/proximos`, { params });
  }

  porMes(ano: number, mes: number): Observable<Evento[]> {
    const params = new HttpParams().set('ano', ano).set('mes', mes);
    return this.http.get<Evento[]>(this.base, { params });
  }
}
