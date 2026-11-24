export interface ProdutoCatalogo {
  id: string;
  retailerId: string | null;
  nome: string | null;
  preco: string | null;
  disponibilidade: string | null;
  imagemUrl: string | null;
  url: string | null;
  statusRevisao: string | null;
  visibilidade: string | null;
  vinculadoOlx: boolean;
  imovelId: string | null;
  imovelTitulo: string | null;
}

export interface CatalogoInfo {
  id: string;
  nome: string | null;
  quantidadeProdutos: number | null;
}
