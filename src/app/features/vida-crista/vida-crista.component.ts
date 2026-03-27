import { Component, OnInit } from '@angular/core';
import { RubricasService } from '../../core/services/rubricas.service';
import { EventosService } from '../../core/services/eventos.service';
import { RubricaResumo, RubricasPaginadas, Evento } from '../../core/models/models';

@Component({
  selector: 'app-vida-crista',
  templateUrl: './vida-crista.component.html',
})
export class VidaCristaComponent implements OnInit {
  rubricas: RubricaResumo[] = [];
  paginacao: Omit<RubricasPaginadas, 'items'> = { totalItens: 0, paginaAtual: 1, totalPaginas: 1 };
  eventos: Evento[] = [];
  categoriaAtiva: string | undefined = undefined;
  carregando = false;

  readonly categorias = ['Família', 'Fé', 'Oração', 'Missões', 'Jovens'];

  constructor(
    private rubricasService: RubricasService,
    private eventosService: EventosService
  ) {}

  ngOnInit(): void {
    this.carregarRubricas(1);
    this.eventosService.proximos(8).subscribe({
      next: (e) => (this.eventos = e),
      error: () => (this.eventos = []),
    });
  }

  carregarRubricas(pagina: number): void {
    this.carregando = true;
    this.rubricasService.listar(pagina, 9, this.categoriaAtiva).subscribe({
      next: (data) => {
        this.rubricas = data.items;
        this.paginacao = { totalItens: data.totalItens, paginaAtual: data.paginaAtual, totalPaginas: data.totalPaginas };
        this.carregando = false;
      },
      error: () => { this.carregando = false; },
    });
  }

  filtrarCategoria(cat: string | undefined): void {
    this.categoriaAtiva = cat;
    this.carregarRubricas(1);
  }

  get paginas(): number[] {
    return Array.from({ length: this.paginacao.totalPaginas }, (_, i) => i + 1);
  }

  formatarData(iso: string): string {
    return new Date(iso).toLocaleDateString('pt', { day: '2-digit', month: 'long', year: 'numeric' });
  }

  formatarEvento(iso: string): { dia: string; mes: string } {
    const d = new Date(iso);
    return {
      dia: d.getDate().toString().padStart(2, '0'),
      mes: d.toLocaleString('pt', { month: 'short' }).toUpperCase(),
    };
  }
}
