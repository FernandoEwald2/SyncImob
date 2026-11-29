export type TipoFonteOlx = 'PaginaOlx' | 'FeedXml' | 'Navegador';

export interface Configuracao {
  metaCatalogoId: string | null;
  tokenConfigurado: boolean;
  tokenFinal: string | null;
  metaApiVersao: string;
  marca: string;
  tipoFonte: TipoFonteOlx;
  olxUrl: string | null;
  feedXmlUrl: string | null;
  maxPaginas: number;
  buscarDetalhes: boolean;
  sincronizacaoAutomatica: boolean;
  intervaloMinutos: number;
  ultimaExecucaoAutomaticaEm: string | null;
  atualizadoEm: string | null;
}

export interface ConfiguracaoUpdate {
  metaCatalogoId: string | null;
  metaAccessToken: string | null;
  metaApiVersao: string;
  marca: string;
  tipoFonte: TipoFonteOlx;
  olxUrl: string | null;
  feedXmlUrl: string | null;
  maxPaginas: number;
  buscarDetalhes: boolean;
  sincronizacaoAutomatica: boolean;
  intervaloMinutos: number;
}
