import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { AIgrejaComponent } from './features/a-igreja/a-igreja.component';
import { VidaCristaComponent } from './features/vida-crista/vida-crista.component';
import { ContactoComponent } from './features/contacto/contacto.component';
import { AmanhaComponent } from './features/amanha/amanha.component';

const routes: Routes = [
  { path: '',             component: HomeComponent       },
  { path: 'a-igreja',    component: AIgrejaComponent    },
  { path: 'vida-crista', component: VidaCristaComponent },
  { path: 'amanha-2026', component: AmanhaComponent     },
  { path: 'contacto',    component: ContactoComponent   },
  {
    path: 'admin',
    loadChildren: () =>
      import('./features/admin/admin.module').then(m => m.AdminModule)
  },
  {
    path: 'mapa',
    loadChildren: () =>
      import('./features/mapa/mapa.module').then(m => m.MapaModule)
  },
  { path: '**',          redirectTo: ''                 },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { scrollPositionRestoration: 'enabled', anchorScrolling: 'enabled' })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
