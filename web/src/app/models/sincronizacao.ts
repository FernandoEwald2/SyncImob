export type TipoSincronizacao = 'ImportacaoOlx' | 'EnvioCatalogo';

export interface SincronizacaoLog {
  id: string;
  tipo: TipoSincronizacao;
  automatica: boolean;
  iniciadoEm: string;
  finalizadoEm: string | null;
  sucesso: boolean;
  lidos: number;
  novos: number;
  atualizados: number;
  removidos: number;
  erros: number;
  mensagem: string | null;
  handlesLote: string[];
}

export interface ResultadoSincronizacao {
  importacao: SincronizacaoLog | null;
  envio: SincronizacaoLog | null;
}

export interface Dashboard {
  totalImoveis: number;
  sincronizados: number;
  pendentes: number;
  comErro: number;
  ignorados: number;
  removidosNaOlx: number;
  catalogoConfigurado: boolean;
  olxConfigurada: boolean;
  fonteNavegador: boolean;
  sincronizacaoAutomatica: boolean;
  sincronizacaoEmAndamento: boolean;
  ultimaImportacao: SincronizacaoLog | null;
  ultimoEnvio: SincronizacaoLog | null;
}

export interface PreviaOlx {
  quantidade: number;
  titulos: string[];
}

export interface StatusLote {
  handle: string;
  status: string;
  finalizado: boolean;
  totalErros: number;
  erros: { retailerId: string | null; mensagem: string }[];
  avisos: { retailerId: string | null; mensagem: string }[];
}

/** Anúncios lidos pelo botão "Enviar ao painel" no navegador (ZAP / Viva Real / OLX). */
export interface ImportacaoNavegador {
  origem: string;
  completa: boolean;
  paginas: { transacao: string | null; jsons: string[] }[];
}
