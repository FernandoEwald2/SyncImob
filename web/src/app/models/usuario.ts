/** Chaves dos menus do painel (iguais às da API). */
export type ChaveMenu = 'dashboard' | 'imoveis' | 'catalogo' | 'sincronizacoes' | 'configuracoes' | 'usuarios';

export interface MenuPainel {
  chave: ChaveMenu;
  nome: string;
  descricao: string;
}

export interface Usuario {
  id: string;
  nome: string;
  login: string;
  email: string | null;
  perfilId: string;
  perfilNome: string;
  ativo: boolean;
  criadoEm: string;
}

export interface Perfil {
  id: string;
  nome: string;
  descricao: string | null;
  menus: ChaveMenu[];
  sistema: boolean;
  quantidadeUsuarios: number;
}

export interface Sessao {
  nome: string;
  login: string;
  email?: string | null;
  perfil: string;
  menus: ChaveMenu[];
}
