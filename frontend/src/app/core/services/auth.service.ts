import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  UsuarioResponse,
} from '../models/auth.models';

const TOKEN_KEY = 'cifrahub_token';
const EXPIRA_EM_KEY = 'cifrahub_token_expira_em';
const USUARIO_KEY = 'cifrahub_usuario';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly authUrl = `${environment.apiUrl}/api/auth`;

  private readonly tokenSignal = signal<string | null>(this.carregarTokenValido());
  private readonly usuarioSignal = signal<UsuarioResponse | null>(this.carregarUsuarioSalvo());

  readonly currentUser = this.usuarioSignal.asReadonly();
  readonly isAuthenticated = computed(() => this.tokenSignal() !== null && !this.estaExpirado());

  registrar(payload: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.authUrl}/registrar`, payload)
      .pipe(tap((response) => this.salvarSessao(response)));
  }

  login(payload: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.authUrl}/login`, payload)
      .pipe(tap((response) => this.salvarSessao(response)));
  }

  obterPerfil(): Observable<UsuarioResponse> {
    return this.http
      .get<UsuarioResponse>(`${this.authUrl}/me`)
      .pipe(tap((usuario) => this.atualizarUsuario(usuario)));
  }

  getToken(): string | null {
    const token = this.tokenSignal();
    if (!token || this.estaExpirado()) {
      this.limparSessaoLocal();
      return null;
    }

    return token;
  }

  logout(redirecionar = true): void {
    this.limparSessaoLocal();

    if (redirecionar) {
      void this.router.navigate(['/login']);
    }
  }

  private salvarSessao(response: AuthResponse): void {
    localStorage.setItem(TOKEN_KEY, response.token);
    localStorage.setItem(EXPIRA_EM_KEY, response.expiraEm);
    localStorage.setItem(USUARIO_KEY, JSON.stringify(response.usuario));

    this.tokenSignal.set(response.token);
    this.usuarioSignal.set(response.usuario);
  }

  private atualizarUsuario(usuario: UsuarioResponse): void {
    localStorage.setItem(USUARIO_KEY, JSON.stringify(usuario));
    this.usuarioSignal.set(usuario);
  }

  private limparSessaoLocal(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(EXPIRA_EM_KEY);
    localStorage.removeItem(USUARIO_KEY);

    this.tokenSignal.set(null);
    this.usuarioSignal.set(null);
  }

  private estaExpirado(): boolean {
    const expiraEm = localStorage.getItem(EXPIRA_EM_KEY);
    if (!expiraEm) {
      return true;
    }

    const dataExpiracao = Date.parse(expiraEm);
    if (Number.isNaN(dataExpiracao)) {
      return true;
    }

    return Date.now() >= dataExpiracao;
  }

  private carregarTokenValido(): string | null {
    const token = localStorage.getItem(TOKEN_KEY);
    if (!token || this.estaExpirado()) {
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(EXPIRA_EM_KEY);
      localStorage.removeItem(USUARIO_KEY);
      return null;
    }

    return token;
  }

  private carregarUsuarioSalvo(): UsuarioResponse | null {
    if (!localStorage.getItem(TOKEN_KEY) || this.estaExpirado()) {
      return null;
    }

    const bruto = localStorage.getItem(USUARIO_KEY);
    if (!bruto) {
      return null;
    }

    try {
      return JSON.parse(bruto) as UsuarioResponse;
    } catch {
      localStorage.removeItem(USUARIO_KEY);
      return null;
    }
  }
}
