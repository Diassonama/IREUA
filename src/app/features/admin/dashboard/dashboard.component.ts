import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import {
  AdminApiService,
  MembroLideranca, CriarMembroDto,
  Evento, CriarEventoDto,
  Rubrica, CriarRubricaDto,
  PedidoOracao
} from '../../../core/services/admin-api.service';

type Tab = 'lideranca' | 'eventos' | 'rubricas' | 'oracao';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
})
export class DashboardComponent implements OnInit {
  tabAtiva: Tab = 'lideranca';

  // Dados
  membros: MembroLideranca[] = [];
  eventos: Evento[] = [];
  rubricas: Rubrica[] = [];
  pedidos: PedidoOracao[] = [];

  // Modal
  modalAberto = false;
  modalTitulo = '';
  modalForm!: FormGroup;
  editandoId: string | null = null;

  // Estado
  loading = false;
  msgErro = '';

  constructor(
    private auth: AuthService,
    private api: AdminApiService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.carregarTodos();
  }

  carregarTodos(): void {
    this.api.getLideranca().subscribe(d => this.membros = d);
    this.api.getEventos().subscribe(d => this.eventos = d);
    this.api.getRubricas().subscribe((d: any) => this.rubricas = d.items ?? d);
    this.api.getPedidos().subscribe(d => this.pedidos = d);
  }

  logout(): void { this.auth.logout(); }

  // ── Liderança ───────────────────────────────────────────────────────────────
  abrirNovoMembro(): void {
    this.editandoId = null;
    this.modalTitulo = 'Novo Membro';
    this.modalForm = this.fb.group({
      nome:           ['', Validators.required],
      cargo:          ['', Validators.required],
      fotoUrl:        [''],
      biografiaCurta: [''],
      ordemExibicao:  [0],
    });
    this.modalAberto = true;
  }

  editarMembro(m: MembroLideranca): void {
    this.editandoId = m.id;
    this.modalTitulo = 'Editar Membro';
    this.modalForm = this.fb.group({
      nome:           [m.nome, Validators.required],
      cargo:          [m.cargo, Validators.required],
      fotoUrl:        [m.fotoUrl],
      biografiaCurta: [m.biografiaCurta],
      ordemExibicao:  [m.ordemExibicao],
    });
    this.modalAberto = true;
  }

  guardarMembro(): void {
    if (this.modalForm.invalid) return;
    const dto: CriarMembroDto = this.modalForm.value;
    const obs = this.editandoId
      ? this.api.atualizarMembro(this.editandoId, dto)
      : this.api.criarMembro(dto);
    obs.subscribe({
      next: () => { this.fecharModal(); this.api.getLideranca().subscribe(d => this.membros = d); },
      error: () => this.msgErro = 'Erro ao guardar membro.'
    });
  }

  deletarMembro(id: string): void {
    if (!confirm('Remover este membro?')) return;
    this.api.deletarMembro(id).subscribe(() =>
      this.membros = this.membros.filter(m => m.id !== id)
    );
  }

  // ── Eventos ─────────────────────────────────────────────────────────────────
  abrirNovoEvento(): void {
    this.editandoId = null;
    this.modalTitulo = 'Novo Evento';
    this.modalForm = this.fb.group({
      titulo:    ['', Validators.required],
      descricao: [''],
      local:     [''],
      dataInicio:['', Validators.required],
      dataFim:   [''],
    });
    this.modalAberto = true;
  }

  editarEvento(e: Evento): void {
    this.editandoId = e.id;
    this.modalTitulo = 'Editar Evento';
    this.modalForm = this.fb.group({
      titulo:    [e.titulo, Validators.required],
      descricao: [e.descricao],
      local:     [e.local],
      dataInicio:[e.dataInicio?.substring(0,10), Validators.required],
      dataFim:   [e.dataFim?.substring(0,10)],
    });
    this.modalAberto = true;
  }

  guardarEvento(): void {
    if (this.modalForm.invalid) return;
    const dto: CriarEventoDto = this.modalForm.value;
    const obs = this.editandoId
      ? this.api.atualizarEvento(this.editandoId, dto)
      : this.api.criarEvento(dto);
    obs.subscribe({
      next: () => { this.fecharModal(); this.api.getEventos().subscribe(d => this.eventos = d); },
      error: () => this.msgErro = 'Erro ao guardar evento.'
    });
  }

  deletarEvento(id: string): void {
    if (!confirm('Remover este evento?')) return;
    this.api.deletarEvento(id).subscribe(() =>
      this.eventos = this.eventos.filter(e => e.id !== id)
    );
  }

  // ── Rubricas ─────────────────────────────────────────────────────────────────
  abrirNovaRubrica(): void {
    this.editandoId = null;
    this.modalTitulo = 'Nova Rúbrica';
    this.modalForm = this.fb.group({
      titulo:            ['', Validators.required],
      conteudo:          ['', Validators.required],
      referenciaBiblica: [''],
      categoria:         [''],
    });
    this.modalAberto = true;
  }

  editarRubrica(r: Rubrica): void {
    this.editandoId = r.id;
    this.modalTitulo = 'Editar Rúbrica';
    this.modalForm = this.fb.group({
      titulo:            [r.titulo, Validators.required],
      conteudo:          [r.conteudo, Validators.required],
      referenciaBiblica: [r.referenciaBiblica],
      categoria:         [r.categoria],
    });
    this.modalAberto = true;
  }

  guardarRubrica(): void {
    if (this.modalForm.invalid) return;
    const dto: CriarRubricaDto = this.modalForm.value;
    const obs = this.editandoId
      ? this.api.atualizarRubrica(this.editandoId, dto)
      : this.api.criarRubrica(dto);
    obs.subscribe({
      next: () => { this.fecharModal(); this.api.getRubricas().subscribe((d: any) => this.rubricas = d.items ?? d); },
      error: () => this.msgErro = 'Erro ao guardar rúbrica.'
    });
  }

  deletarRubrica(id: string): void {
    if (!confirm('Remover esta rúbrica?')) return;
    this.api.deletarRubrica(id).subscribe(() =>
      this.rubricas = this.rubricas.filter(r => r.id !== id)
    );
  }

  // ── Pedidos de Oração ────────────────────────────────────────────────────────
  marcarAtendido(id: string): void {
    this.api.marcarAtendido(id).subscribe(() =>
      this.pedidos = this.pedidos.filter(p => p.id !== id)
    );
  }

  // ── Modal ────────────────────────────────────────────────────────────────────
  fecharModal(): void {
    this.modalAberto = false;
    this.editandoId = null;
    this.msgErro = '';
  }

  guardarModal(): void {
    switch (this.tabAtiva) {
      case 'lideranca': this.guardarMembro(); break;
      case 'eventos':   this.guardarEvento(); break;
      case 'rubricas':  this.guardarRubrica(); break;
    }
  }
}
