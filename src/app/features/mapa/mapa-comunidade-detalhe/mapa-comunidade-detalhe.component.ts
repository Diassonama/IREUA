import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ComunidadesService } from '../../../core/services/comunidades.service';
import { Comunidade, UnidadeIgreja } from '../../../core/models/models';

@Component({
  selector: 'app-mapa-comunidade-detalhe',
  templateUrl: './mapa-comunidade-detalhe.component.html',
  styleUrls: ['./mapa-comunidade-detalhe.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MapaComunidadeDetalheComponent implements OnInit {
  comunidade: Comunidade | null = null;
  carregando = true;

  constructor(
    private route: ActivatedRoute,
    private comunidadesService: ComunidadesService,
    private cdr: ChangeDetectorRef,
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (!id) {
      this.carregando = false;
      this.cdr.markForCheck();
      return;
    }

    this.comunidadesService.obterPorId(id).subscribe({
      next: (data) => {
        this.comunidade = data;
        this.carregando = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.comunidade = null;
        this.carregando = false;
        this.cdr.markForCheck();
      },
    });
  }

  unidadesPorTipo(tipo: 'Ministerio' | 'Centro' | 'Congregacao'): UnidadeIgreja[] {
    if (!this.comunidade?.unidades?.length) return [];

    const normalizado = this.normalizarTipo(tipo);
    return this.comunidade.unidades.filter(u => this.normalizarTipo(u.tipoUnidade) === normalizado);
  }

  totalPorTipo(tipo: 'Ministerio' | 'Centro' | 'Congregacao'): number {
    return this.unidadesPorTipo(tipo).length;
  }

  private normalizarTipo(tipo: string | null | undefined): string {
    if (!tipo) return '';

    const base = tipo
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .replace(/\s+/g, '')
      .toLowerCase();

    if (base.startsWith('ministerio')) return 'ministerio';
    if (base.startsWith('centro')) return 'centro';
    if (base.startsWith('congregacao') || base.startsWith('congrega')) return 'congregacao';

    return base;
  }
}
