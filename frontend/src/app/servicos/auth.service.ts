import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { API_URL } from './api';

interface Sessao {
  token: string;
  expiraEm: string;
}

const CHAVE = 'oficina.sessao';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly sessao = signal<Sessao | null>(this.carregar());

  entrar(login: string, senha: string) {
    return this.http.post<Sessao>(`${API_URL}/auth/login`, { login, senha }).pipe(
      tap((sessao) => {
        localStorage.setItem(CHAVE, JSON.stringify(sessao));
        this.sessao.set(sessao);
      }),
    );
  }

  sair(): void {
    localStorage.removeItem(CHAVE);
    this.sessao.set(null);
    this.router.navigate(['/login']);
  }

  logado(): boolean {
    const sessao = this.sessao();
    return sessao !== null && new Date(sessao.expiraEm) > new Date();
  }

  token(): string | null {
    return this.logado() ? this.sessao()!.token : null;
  }

  private carregar(): Sessao | null {
    try {
      return JSON.parse(localStorage.getItem(CHAVE) ?? 'null');
    } catch {
      return null;
    }
  }
}
