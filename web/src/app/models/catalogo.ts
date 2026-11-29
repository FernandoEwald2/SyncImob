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

/** Imóvel que provavelmente já está no catálogo (produto cadastrado à mão). */
export interface SugestaoVinculo {
  imovelId: string;
  imovelCodigo: string;
  imovelTitulo: string;
  imovelPreco: number | null;
  imovelImagem: string | null;
  imovelLocal: string | null;
  produtoId: string;
  produtoRetailerId: string | null;
  produtoNome: string | null;
  produtoPreco: string | null;
  produtoImagem: string | null;
  pontuacao: number;
  motivos: string[];
}

export interface ConferenciaCatalogo {
  totalProdutosCatalogo: number;
  produtosVinculados: number;
  imoveisNovos: number;
  sugestoes: SugestaoVinculo[];
}
