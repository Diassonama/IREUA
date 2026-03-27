import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PedidoOracao } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ContactoService {
  private base = `${environment.apiUrl}/contacto`;

  constructor(private http: HttpClient) {}

  enviarPedidoOracao(pedido: PedidoOracao): Observable<any> {
    return this.http.post(`${this.base}/oracao`, pedido);
  }
}
