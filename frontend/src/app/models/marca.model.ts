export interface Marca {
  id: string;
  nome: string;
  codigoErp: string;
  chave: string;
  markupPadraoColecao: number;
  markupPadraoEstoque: number;
  valorMinimoPedido: number;
  parcelaMinima: number;
  quantidadeMinima: number;
  criadoEmUtc: string;
  atualizadoEmUtc?: string | null;
}

export interface SalvarMarcaRequest {
  nome: string;
  codigoErp: string;
  chave: string;
  markupPadraoColecao: number;
  markupPadraoEstoque: number;
  valorMinimoPedido: number;
  parcelaMinima: number;
  quantidadeMinima: number;
}
