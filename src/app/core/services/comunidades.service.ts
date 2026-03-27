import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Comunidade, CriarComunidadeDto, UnidadeIgreja, GaleriaFoto } from '../models/models';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ComunidadesService {
  private base = `${environment.apiUrl}/comunidades`;

  constructor(private http: HttpClient) {}

  obterTodas(): Observable<Comunidade[]> {
    return this.http.get<Comunidade[]>(this.base);
  }

  obterPorId(id: string): Observable<Comunidade> {
    return this.http.get<Comunidade>(`${this.base}/${id}`);
  }

  criar(dto: CriarComunidadeDto): Observable<Comunidade> {
    return this.http.post<Comunidade>(this.base, dto);
  }

  atualizar(id: string, dto: CriarComunidadeDto): Observable<Comunidade> {
    return this.http.put<Comunidade>(`${this.base}/${id}`, dto);
  }

  eliminar(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  // Unidades
  obterUnidades(comunidadeId: string): Observable<UnidadeIgreja[]> {
    return this.http.get<UnidadeIgreja[]>(`${this.base}/${comunidadeId}/unidades`);
  }

  criarUnidade(comunidadeId: string, dto: Partial<UnidadeIgreja>): Observable<UnidadeIgreja> {
    return this.http.post<UnidadeIgreja>(`${this.base}/${comunidadeId}/unidades`, dto);
  }

  eliminarUnidade(comunidadeId: string, unidadeId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${comunidadeId}/unidades/${unidadeId}`);
  }

  // Galeria
  obterFotos(comunidadeId: string): Observable<GaleriaFoto[]> {
    return this.http.get<GaleriaFoto[]>(`${this.base}/${comunidadeId}/fotos`);
  }

  adicionarFoto(comunidadeId: string, url: string, legenda?: string): Observable<GaleriaFoto> {
    return this.http.post<GaleriaFoto>(`${this.base}/${comunidadeId}/fotos`, { comunidadeId, url, legenda });
  }

  eliminarFoto(comunidadeId: string, fotoId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${comunidadeId}/fotos/${fotoId}`);
  }
}
