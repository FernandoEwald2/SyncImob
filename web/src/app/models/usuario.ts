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
  /** Usuário principal (ADMIN_LOGIN): não pode ser desativado nem sair do perfil Administrador. */
  principal: boolean;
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
  /** Tem o perfil Administrador (pode ativar e desativar usuários). */
  administrador?: boolean;
  menus: ChaveMenu[];
}
