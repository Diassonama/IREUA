import { Component, OnInit } from '@angular/core';
import { LiderancaService } from '../../core/services/lideranca.service';
import { MembroLideranca } from '../../core/models/models';

@Component({
  selector: 'app-a-igreja',
  templateUrl: './a-igreja.component.html',
})
export class AIgrejaComponent implements OnInit {
  lideranca: MembroLideranca[] = [];

  constructor(private liderancaService: LiderancaService) {}

  ngOnInit(): void {
    this.liderancaService.listar().subscribe({
      next: (l) => (this.lideranca = l),
      error: () => (this.lideranca = []),
    });
  }
}
