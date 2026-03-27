import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Rubrica, RubricaResumo, RubricasPaginadas } from '../models/models';

@Injectable({ providedIn: 'root' })
export class RubricasService {
  private base = `${environment.apiUrl}/rubricas`;

  constructor(private http: HttpClient) {}

  listar(pagina = 1, tamanhoPagina = 9, categoria?: string): Observable<RubricasPaginadas> {
    let params = new HttpParams()
      .set('pagina', pagina)
      .set('tamanhoPagina', tamanhoPagina);
    if (categoria) params = params.set('categoria', categoria);
    return this.http.get<RubricasPaginadas>(this.base, { params });
  }

  obterDestaque(): Observable<Rubrica> {
    return this.http.get<Rubrica>(`${this.base}/destaque`);
  }

  obterPorId(id: string): Observable<Rubrica> {
    return this.http.get<Rubrica>(`${this.base}/${id}`);
  }
}
