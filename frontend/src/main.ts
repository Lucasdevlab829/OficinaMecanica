import { registerLocaleData } from '@angular/common';
import localePt from '@angular/common/locales/pt';
import { LOCALE_ID } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { App } from './app/app';
import { rotas } from './app/rotas';
import { tokenInterceptor } from './app/interceptors/token.interceptor';

registerLocaleData(localePt, 'pt-BR');

bootstrapApplication(App, {
  providers: [
    { provide: LOCALE_ID, useValue: 'pt-BR' },
    provideRouter(rotas, withComponentInputBinding()),
    provideHttpClient(withInterceptors([tokenInterceptor])),
  ],
}).catch((erro) => console.error(erro));
