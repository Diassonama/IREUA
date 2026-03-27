import { Component, OnInit, OnDestroy } from '@angular/core';
import { RubricasService } from '../../core/services/rubricas.service';
import { EventosService } from '../../core/services/eventos.service';
import { Rubrica, Evento } from '../../core/models/models';

interface Slide {
  tag: string;
  titulo: string;
  subtitulo: string;
  versiculo: string;
  referencia: string;
  cta1Label: string;
  cta1Link: string;
  cta2Label: string;
  cta2Link: string;
  gradiente: string;
}

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
})
export class HomeComponent implements OnInit, OnDestroy {
  destaque: Rubrica | null = null;
  eventos: Evento[] = [];

  // ── Carrossel ──────────────────────────────────────────────────────────────
  slideAtivo = 0;
  progresso = 0;
  private timer: any;
  private progressTimer: any;
  readonly DURACAO = 6000;
  readonly INTERVALO = 50;

  slides: Slide[] = [
    {
      tag: 'Bem-vindo à IREUA',
      titulo: 'Onde a Fé',
      subtitulo: 'Transforma Vidas',
      versiculo: '"Porque Deus amou o mundo de tal maneira que deu o seu Filho unigénito, para que todo aquele que nele crê não pereça, mas tenha a vida eterna."',
      referencia: 'João 3:16',
      cta1Label: '▶ Assista ao Vivo',
      cta1Link: '#',
      cta2Label: '📍 Como Chegar',
      cta2Link: '/contacto',
      gradiente: 'from-[#0D2240] via-[#1a3a5c] to-[#0D2240]',
    },
    {
      tag: 'Cadastramento 2026',
      titulo: 'Renova a tua',
      subtitulo: 'Membresía IREUA',
      versiculo: '"Não abandonando a nossa congregação, como é costume de alguns, mas exortando-nos uns aos outros."',
      referencia: 'Hebreus 10:25',
      cta1Label: '📋 Saber Mais',
      cta1Link: '/amanha-2026',
      cta2Label: '📞 Contactar',
      cta2Link: '/contacto',
      gradiente: 'from-[#1a1a2e] via-[#16213e] to-[#0f3460]',
    },
    {
      tag: 'Vida Cristã',
      titulo: 'Cresce na',
      subtitulo: 'Palavra de Deus',
      versiculo: '"A tua palavra é lâmpada para os meus pés e luz para o meu caminho."',
      referencia: 'Salmos 119:105',
      cta1Label: '📖 Rúbricas',
      cta1Link: '/vida-crista',
      cta2Label: '📅 Próximos Eventos',
      cta2Link: '/vida-crista',
      gradiente: 'from-[#0D2240] via-[#0d3d2e] to-[#0D2240]',
    },
  ];

  constructor(
    private rubricasService: RubricasService,
    private eventosService: EventosService
  ) {}

  ngOnInit(): void {
    this.rubricasService.obterDestaque().subscribe({
      next: (r) => (this.destaque = r),
      error: () => (this.destaque = null),
    });
    this.eventosService.proximos(4).subscribe({
      next: (e) => (this.eventos = e),
      error: () => (this.eventos = []),
    });
    this.iniciarCarrossel();
  }

  ngOnDestroy(): void {
    this.pararCarrossel();
  }

  iniciarCarrossel(): void {
    this.progresso = 0;
    this.progressTimer = setInterval(() => {
      this.progresso += (this.INTERVALO / this.DURACAO) * 100;
      if (this.progresso >= 100) {
        this.proximo();
      }
    }, this.INTERVALO);
  }

  pararCarrossel(): void {
    clearInterval(this.progressTimer);
  }

  irParaSlide(i: number): void {
    this.pararCarrossel();
    this.slideAtivo = i;
    this.progresso = 0;
    this.iniciarCarrossel();
  }

  proximo(): void {
    this.slideAtivo = (this.slideAtivo + 1) % this.slides.length;
    this.progresso = 0;
  }

  anterior(): void {
    this.pararCarrossel();
    this.slideAtivo = (this.slideAtivo - 1 + this.slides.length) % this.slides.length;
    this.progresso = 0;
    this.iniciarCarrossel();
  }

  formatarData(iso: string): { dia: string; mes: string } {
    const d = new Date(iso);
    return {
      dia: d.getDate().toString().padStart(2, '0'),
      mes: d.toLocaleString('pt', { month: 'short' }).toUpperCase(),
    };
  }
}
