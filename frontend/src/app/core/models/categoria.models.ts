export enum TipoCategoria {
  Receita = 1,
  Despesa = 2,
}

export interface CategoriaResponse {
  id: number;
  nome: string;
  tipo: TipoCategoria;
}

export interface CriarCategoriaRequest {
  nome: string;
  tipo: TipoCategoria;
}

export interface AtualizarCategoriaRequest {
  nome: string;
  tipo: TipoCategoria;
}
