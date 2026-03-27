import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API = 'http://localhost:5050/api';

// ─── Tipos ────────────────────────────────────────────────────────────────────
export interface MembroLideranca {
  id: string;
  nome: string;
  cargo: string;
  fotoUrl: string;
  biografiaCurta: string;
  ordemExibicao: number;
  ativo: boolean;
}

export interface CriarMembroDto {
  nome: string;
  cargo: string;
  fotoUrl: string;
  biografiaCurta: string;
  ordemExibicao: number;
}

export interface Evento {
  id: string;
  titulo: string;
  descricao: string;
  local: string;
  dataInicio: string;
  dataFim: string;
  ativo: boolean;
}

export interface CriarEventoDto {
  titulo: string;
  descricao: string;
  local: string;
  dataInicio: string;
  dataFim: string;
}

export interface Rubrica {
  id: string;
  titulo: string;
  conteudo: string;
  referenciaBiblica: string;
  categoria: string;
  dataPublicacao: string;
  ativo: boolean;
}

export interface CriarRubricaDto {
  titulo: string;
  conteudo: string;
  referenciaBiblica: string;
  categoria: string;
}

export interface PedidoOracao {
  id: string;
  nomeSolicitante: string;
  pedido: string;
  dataEnvio: string;
  atendido: boolean;
}

// ─── Serviço ──────────────────────────────────────────────────────────────────
@Injectable({ providedIn: 'root' })
export class AdminApiService {
  constructor(private http: HttpClient) {}

  // Liderança
  getLideranca(): Observable<MembroLideranca[]> {
    return this.http.get<MembroLideranca[]>(`${API}/lideranca`);
  }
  criarMembro(dto: CriarMembroDto): Observable<MembroLideranca> {
    return this.http.post<MembroLideranca>(`${API}/lideranca`, dto);
  }
  atualizarMembro(id: string, dto: CriarMembroDto): Observable<MembroLideranca> {
    return this.http.put<MembroLideranca>(`${API}/lideranca/${id}`, dto);
  }
  deletarMembro(id: string): Observable<void> {
    return this.http.delete<void>(`${API}/lideranca/${id}`);
  }

  // Eventos
  getEventos(): Observable<Evento[]> {
    return this.http.get<Evento[]>(`${API}/eventos`);
  }
  criarEvento(dto: CriarEventoDto): Observable<Evento> {
    return this.http.post<Evento>(`${API}/eventos`, dto);
  }
  atualizarEvento(id: string, dto: CriarEventoDto): Observable<Evento> {
    return this.http.put<Evento>(`${API}/eventos/${id}`, dto);
  }
  deletarEvento(id: string): Observable<void> {
    return this.http.delete<void>(`${API}/eventos/${id}`);
  }

  // Rubricas
  getRubricas(): Observable<any> {
    return this.http.get(`${API}/rubricas?pagina=1&tamanhoPagina=50`);
  }
  criarRubrica(dto: CriarRubricaDto): Observable<Rubrica> {
    return this.http.post<Rubrica>(`${API}/rubricas`, dto);
  }
  atualizarRubrica(id: string, dto: CriarRubricaDto): Observable<Rubrica> {
    return this.http.put<Rubrica>(`${API}/rubricas/${id}`, dto);
  }
  deletarRubrica(id: string): Observable<void> {
    return this.http.delete<void>(`${API}/rubricas/${id}`);
  }

  // Pedidos de Oração
  getPedidos(): Observable<PedidoOracao[]> {
    return this.http.get<PedidoOracao[]>(`${API}/pedidosoracao`);
  }
  marcarAtendido(id: string): Observable<void> {
    return this.http.put<void>(`${API}/pedidosoracao/${id}/atendido`, {});
  }
}
