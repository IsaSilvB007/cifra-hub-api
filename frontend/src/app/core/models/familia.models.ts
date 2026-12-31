export interface MembroFamiliaResponse {
  id: number;
  nome: string;
  email: string;
  papel?: string;
}

export interface FamiliaResponse {
  id: number;
  nome: string;
  codigoConvite: string;
  membros: MembroFamiliaResponse[];
}

export interface CriarFamiliaRequest {
  nome: string;
}

export interface EntrarFamiliaRequest {
  codigoConvite: string;
}
