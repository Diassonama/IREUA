import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { MapaComunidadesComponent } from './mapa-comunidades/mapa-comunidades.component';
import { MapaComunidadeDetalheComponent } from './mapa-comunidade-detalhe/mapa-comunidade-detalhe.component';

const routes: Routes = [
  { path: '', component: MapaComunidadesComponent },
  { path: ':id', component: MapaComunidadeDetalheComponent },
];

@NgModule({
  declarations: [MapaComunidadesComponent, MapaComunidadeDetalheComponent],
  imports: [CommonModule, RouterModule.forChild(routes)],
})
export class MapaModule {}
