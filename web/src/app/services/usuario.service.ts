import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { md5 } from './md5';
import { ChaveMenu, MenuPainel, Perfil, Usuario } from '../models/usuario';

/** Cadastro de usuários e perfis. As senhas saem daqui já em MD5. */
@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private readonly api = inject(ApiService);

  listar(): Observable<Usuario[]> {
    return this.api.get<Usuario[]>('Usuario');
  }

  criar(dados: { nome: string; login: string; email: string; perfilId: string; senha: string }): Observable<Usuario> {
    return this.api.post<Usuario>('Usuario', { ...dados, email: dados.email.trim() || null, senha: md5(dados.senha) });
  }

  atualizar(id: string, dados: { nome: string; email: string; perfilId: string; ativo: boolean; novaSenha: string }): Observable<Usuario> {
    return this.api.put<Usuario>(`Usuario/${id}`, { ...dados, email: dados.email.trim() || null, novaSenha: dados.novaSenha ? md5(dados.novaSenha) : null });
  }

  listarPerfis(): Observable<Perfil[]> {
    return this.api.get<Perfil[]>('Perfil');
  }

  listarMenus(): Observable<MenuPainel[]> {
    return this.api.get<MenuPainel[]>('Perfil/menus');
  }

  criarPerfil(dados: { nome: string; descricao: string; menus: ChaveMenu[] }): Observable<Perfil> {
    return this.api.post<Perfil>('Perfil', dados);
  }

  atualizarPerfil(id: string, dados: { nome: string; descricao: string; menus: ChaveMenu[] }): Observable<Perfil> {
    return this.api.put<Perfil>(`Perfil/${id}`, dados);
  }

  excluirPerfil(id: string): Observable<void> {
    return this.api.delete<void>(`Perfil/${id}`);
  }
}
