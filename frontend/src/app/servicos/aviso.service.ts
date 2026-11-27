import { Injectable, signal } from '@angular/core';

/** Mensagem de sucesso exibida por alguns segundos. */
@Injectable({ providedIn: 'root' })
export class AvisoService {
  readonly mensagem = signal('');
  private temporizador?: ReturnType<typeof setTimeout>;

  mostrar(texto: string): void {
    clearTimeout(this.temporizador);
    this.mensagem.set(texto);
    this.temporizador = setTimeout(() => this.mensagem.set(''), 3000);
  }
}
