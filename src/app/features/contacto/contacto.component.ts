import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ContactoService } from '../../core/services/contacto.service';

@Component({
  selector: 'app-contacto',
  templateUrl: './contacto.component.html',
})
export class ContactoComponent {
  form: FormGroup;
  enviado = false;
  erro = false;
  enviando = false;

  constructor(private fb: FormBuilder, private contactoService: ContactoService) {
    this.form = this.fb.group({
      nomeSolicitante: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.email]],
      pedido: ['', [Validators.required, Validators.minLength(10)]],
    });
  }

  enviar(): void {
    if (this.form.invalid) return;
    this.enviando = true;
    this.erro = false;
    this.contactoService.enviarPedidoOracao(this.form.value).subscribe({
      next: () => { this.enviado = true; this.enviando = false; this.form.reset(); },
      error: () => { this.erro = true;   this.enviando = false; },
    });
  }
}
