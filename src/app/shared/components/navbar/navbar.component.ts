import { Component, HostListener } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
})
export class NavbarComponent {
  scrolled = false;
  menuOpen = false;

  navLinks = [
    { path: '/',             label: 'Home',               exact: true  },
    { path: '/a-igreja',     label: 'A Igreja',           exact: false },
    { path: '/vida-crista',  label: 'Vida Cristã',        exact: false },
    { path: '/amanha-2026',  label: 'Cadastramento 2026', exact: false },
    { path: '/contacto',     label: 'Contacto',           exact: false },
    { path: '/mapa',         label: 'Comunidades',        exact: false },
  ];

  constructor(public auth: AuthService, private router: Router) {}

  get forceDarkNavbar(): boolean {
    return this.router.url.startsWith('/mapa');
  }

  @HostListener('window:scroll')
  onScroll(): void {
    this.scrolled = window.scrollY > 60;
  }

  toggleMenu(): void {
    this.menuOpen = !this.menuOpen;
  }

  irParaAdmin(): void {
    this.menuOpen = false;
    this.router.navigate(['/admin']);
  }

  irParaLogin(): void {
    this.menuOpen = false;
    this.router.navigate(['/admin/login']);
  }

  logout(): void {
    this.menuOpen = false;
    this.auth.logout();
  }
}
