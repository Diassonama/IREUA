import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { ComunidadesService } from '../../../core/services/comunidades.service';
import { Comunidade, RedesSociais, StatusFuncionamento } from '../../../core/models/models';

@Component({
  selector: 'app-mapa-comunidades',
  templateUrl: './mapa-comunidades.component.html',
  styleUrls: ['./mapa-comunidades.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MapaComunidadesComponent implements OnInit {
  comunidades: Comunidade[] = [];
  carregando = true;
  termoBusca = '';
  filtroStatus: StatusFuncionamento | 'Todos' = 'Todos';

  readonly STATUS_LABELS: Record<StatusFuncionamento, string> = {
    Ativa: 'Ativa',
    EmReforma: 'Em Reforma',
    Planeada: 'Planeada',
  };

  readonly STATUS_CLASSES: Record<StatusFuncionamento, string> = {
    Ativa: 'bg-green-500/20 text-green-400 border-green-500/30',
    EmReforma: 'bg-yellow-500/20 text-yellow-400 border-yellow-500/30',
    Planeada: 'bg-blue-500/20 text-blue-400 border-blue-500/30',
  };

  constructor(
    private comunidadesService: ComunidadesService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    this.comunidadesService.obterTodas().subscribe({
      next: (data) => {
        this.comunidades = data;
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.carregando = false;
        this.cdr.markForCheck();
      }
    });
  }

  totalMembros(): number {
    return this.comunidadesFiltradas.reduce((s, c) => s + c.qtdMembros, 0);
  }

  totalUnidades(): number {
    return this.comunidadesFiltradas.reduce((s, c) => s + (c.unidades?.length || 0), 0);
  }

  get comunidadesFiltradas(): Comunidade[] {
    const termo = this.termoBusca.trim().toLowerCase();

    return this.comunidades.filter((comunidade) => {
      const porStatus = this.filtroStatus === 'Todos' || comunidade.status === this.filtroStatus;
      if (!porStatus) return false;

      if (!termo) return true;

      const baseTexto = [
        comunidade.nome,
        comunidade.slogan,
        comunidade.enderecoCompleto,
        comunidade.descricao,
      ]
        .filter(Boolean)
        .join(' ')
        .toLowerCase();

      return baseTexto.includes(termo);
    });
  }

  onBusca(valor: string): void {
    this.termoBusca = valor;
  }

  definirFiltroStatus(status: StatusFuncionamento | 'Todos'): void {
    this.filtroStatus = status;
  }

  totalPorStatus(status: StatusFuncionamento): number {
    return this.comunidades.filter(c => c.status === status).length;
  }

  redesSociaisDa(comunidade: Comunidade): RedesSociais {
    try {
      return comunidade.redesSociaisJson ? JSON.parse(comunidade.redesSociaisJson) : {};
    } catch {
      return {};
    }
  }
}
