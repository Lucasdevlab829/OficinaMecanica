import { Component, input } from '@angular/core';

@Component({
  selector: 'app-lista-erros',
  template: `
    @if (erros().length) {
      <ul class="erros">
        @for (erro of erros(); track erro) {
          <li>{{ erro }}</li>
        }
      </ul>
    }
  `,
})
export class ListaErros {
  readonly erros = input<string[]>([]);
}
