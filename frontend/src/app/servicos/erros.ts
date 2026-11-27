import { HttpErrorResponse } from '@angular/common/http';

/** Extrai as mensagens enviadas pela API. */
export function mensagensDeErro(resposta: HttpErrorResponse): string[] {
  if (resposta.status === 0) {
    return ['Não foi possível acessar a API. Verifique se ela está em execução.'];
  }
  return resposta.error?.erros ?? [`Erro ${resposta.status} ao processar a requisição.`];
}
