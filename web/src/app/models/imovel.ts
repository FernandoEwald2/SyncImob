export type StatusImovel = 'Pendente' | 'Sincronizado' | 'Erro' | 'RemovidoDoCatalogo' | 'Ignorado';

export interface Imovel {
  id: string;
  codigoOlx: string;
  retailerId: string;
  retailerIdVinculado: string | null;
  titulo: string;
  descricao: string | null;
  preco: number | null;
  tipoNegocio: string | null;
  tipoImovel: string | null;
  cidade: string | null;
  bairro: string | null;
  uf: string | null;
  quartos: number | null;
  banheiros: number | null;
  vagas: number | null;
  areaM2: number | null;
  urlAnuncio: string;
  imagens: string[];
  tituloPersonalizado: string | null;
  descricaoPersonalizada: string | null;
  precoPersonalizado: number | null;
  tituloEfetivo: string;
  precoEfetivo: number | null;
  sincronizarNoCatalogo: boolean;
  confirmadoNovo: boolean;
  removidoNaOlx: boolean;
  status: StatusImovel;
  ultimaImportacaoEm: string | null;
  ultimaSincronizacaoEm: string | null;
  ultimoErro: string | null;
  criadoEm: string;
}

export interface ImovelFiltro {
  page: number;
  pageSize: number;
  busca?: string;
  status?: StatusImovel | '';
  sincronizarNoCatalogo?: boolean | '';
  incluirRemovidos?: boolean;
}

export interface ImovelUpdate {
  sincronizarNoCatalogo: boolean;
  tituloPersonalizado: string | null;
  descricaoPersonalizada: string | null;
  precoPersonalizado: number | null;
}
