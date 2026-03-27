import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
})
export class LoginComponent {
  form: FormGroup;
  loading = false;
  erro = '';

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) {
    this.form = this.fb.group({
      email:    ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
    });

    // Se já está logado, redirecionar para dashboard
    if (this.auth.isLoggedIn()) {
      this.router.navigate(['/admin']);
    }
  }

  submeter(): void {
    if (this.form.invalid) return;
    this.loading = true;
    this.erro = '';

    const { email, password } = this.form.value;
    this.auth.login(email, password).subscribe({
      next: () => this.router.navigate(['/admin']),
      error: (err) => {
        this.loading = false;
        this.erro = err?.error?.message ?? 'Credenciais inválidas. Tente novamente.';
      }
    });
  }
}
