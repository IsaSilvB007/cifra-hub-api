export interface RegisterRequest {
  nome: string;
  email: string;
  senha: string;
}

export interface LoginRequest {
  email: string;
  senha: string;
}

export interface UsuarioResponse {
  id: number;
  nome: string;
  email: string;
  criadoEm: string;
}

export interface AuthResponse {
  token: string;
  expiraEm: string;
  usuario: UsuarioResponse;
}
