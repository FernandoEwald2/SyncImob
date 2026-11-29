import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ChaveMenu, MenuPainel, Perfil, Usuario } from '../../models/usuario';
import { UsuarioService } from '../../services/usuario.service';
import { AuthService } from '../../services/auth.service';
import { MensagemService } from '../../services/mensagem.service';
import { MostrarSenha } from '../../componentes/mostrar-senha/mostrar-senha';

type Aba = 'usuarios' | 'perfis';

/** Cadastro de usuários e de perfis (o perfil define os menus que o usuário vê). */
@Component({
  selector: 'app-usuarios',
  imports: [MostrarSenha, ReactiveFormsModule, DatePipe],
  templateUrl: './usuarios.html',
})
export class Usuarios implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(UsuarioService);
  private readonly auth = inject(AuthService);
  private readonly mensagens = inject(MensagemService);

  protected readonly aba = signal<Aba>('usuarios');
  protected readonly usuarios = signal<Usuario[]>([]);
  protected readonly perfis = signal<Perfil[]>([]);
  protected readonly menus = signal<MenuPainel[]>([]);

  /** Id do perfil Administrador (o perfil do sistema). */
  private readonly perfilAdministradorId = computed(() => this.perfis().find((p) => p.sistema)?.id);
  /** Quem não é administrador não dá o perfil Administrador a ninguém (a API também confere). */
  protected readonly perfisEscolhiveis = computed(() =>
    this.auth.administrador() ? this.perfis() : this.perfis().filter((p) => !p.sistema)
  );
  protected readonly salvando = signal(false);

  /** Usuário em edição: null = formulário fechado, 'novo' = cadastro. */
  protected readonly usuarioEditado = signal<Usuario | 'novo' | null>(null);
  /** Perfil em edição: null = formulário fechado, 'novo' = cadastro. */
  protected readonly perfilEditado = signal<Perfil | 'novo' | null>(null);

  protected readonly formUsuario = this.fb.nonNullable.group({
    nome: ['', [Validators.required, Validators.maxLength(150)]],
    login: ['', [Validators.required, Validators.pattern(/^[a-zA-Z0-9._-]{3,50}$/)]],
    email: ['', [Validators.email, Validators.maxLength(255)]],
    perfilId: ['', Validators.required],
    ativo: [true],
    senha: ['', [Validators.minLength(6)]],
  });

  protected readonly formPerfil = this.fb.nonNullable.group({
    nome: ['', [Validators.required, Validators.maxLength(80)]],
    descricao: ['', Validators.maxLength(300)],
  });
  /** Menus marcados no formulário de perfil. */
  protected readonly menusMarcados = signal<ChaveMenu[]>([]);

  ngOnInit(): void {
    this.carregar();
    this.service.listarMenus().subscribe({ next: (m) => this.menus.set(m), error: (m: string) => this.mensagens.erro(m) });
  }

  protected carregar(): void {
    this.service.listar().subscribe({ next: (u) => this.usuarios.set(u), error: (m: string) => this.mensagens.erro(m) });
    this.service.listarPerfis().subscribe({ next: (p) => this.perfis.set(p), error: (m: string) => this.mensagens.erro(m) });
  }

  protected nomeMenu(chave: ChaveMenu): string {
    return this.menus().find((m) => m.chave === chave)?.nome ?? chave;
  }

  protected ehEuMesmo(u: Usuario): boolean {
    return u.login === this.auth.login();
  }

  /** Usuários do perfil Administrador só são alterados por outro administrador. */
  protected podeEditar(u: Usuario): boolean {
    return this.auth.administrador() || u.perfilId !== this.perfilAdministradorId();
  }

  /** Só o perfil Administrador ativa/desativa, ninguém desativa a si mesmo e o usuário principal nunca é desativado. */
  protected podeMudarSituacao(u: Usuario): boolean {
    return this.auth.administrador() && !this.ehEuMesmo(u) && !u.principal;
  }

  protected motivoSemSituacao(u: Usuario): string {
    if (u.principal) return 'Usuário principal do sistema: não pode ser desativado e fica sempre no perfil Administrador.';
    if (this.ehEuMesmo(u)) return 'Você não pode desativar o seu próprio usuário nem trocar o seu perfil.';
    return 'Só usuários com o perfil Administrador podem ativar ou desativar usuários.';
  }

  // ---------- Usuários ----------

  protected novoUsuario(): void {
    this.formUsuario.reset({ nome: '', login: '', email: '', perfilId: '', ativo: true, senha: '' });
    this.formUsuario.controls.login.enable();
    this.formUsuario.controls.perfilId.enable();
    this.formUsuario.controls.senha.setValidators([Validators.required, Validators.minLength(6)]);
    this.formUsuario.controls.senha.updateValueAndValidity();
    this.usuarioEditado.set('novo');
  }

  protected editarUsuario(u: Usuario): void {
    this.formUsuario.reset({ nome: u.nome, login: u.login, email: u.email ?? '', perfilId: u.perfilId, ativo: u.ativo, senha: '' });
    this.formUsuario.controls.login.disable(); // login não muda depois de criado
    // O próprio perfil e o do usuário principal não mudam (a API também confere)
    if (u.principal || this.ehEuMesmo(u)) this.formUsuario.controls.perfilId.disable();
    else this.formUsuario.controls.perfilId.enable();
    this.formUsuario.controls.senha.setValidators([Validators.minLength(6)]);
    this.formUsuario.controls.senha.updateValueAndValidity();
    this.usuarioEditado.set(u);
  }

  protected salvarUsuario(): void {
    if (this.formUsuario.invalid) {
      this.formUsuario.markAllAsTouched();
      return;
    }
    const editado = this.usuarioEditado();
    const v = this.formUsuario.getRawValue();
    const pedido =
      editado === 'novo'
        ? this.service.criar({ nome: v.nome, login: v.login, email: v.email, perfilId: v.perfilId, senha: v.senha })
        : this.service.atualizar(editado!.id, { nome: v.nome, email: v.email, perfilId: v.perfilId, ativo: v.ativo, novaSenha: v.senha });

    this.salvando.set(true);
    pedido.subscribe({
      next: () => {
        this.salvando.set(false);
        this.mensagens.sucesso(editado === 'novo' ? 'Usuário cadastrado.' : 'Usuário atualizado.');
        this.usuarioEditado.set(null);
        this.carregar();
        if (editado !== 'novo' && this.ehEuMesmo(editado!)) this.auth.atualizarSessao().subscribe({ error: () => undefined });
      },
      error: (m: string) => {
        this.salvando.set(false);
        this.mensagens.erro(m);
      },
    });
  }

  // ---------- Perfis ----------

  protected novoPerfil(): void {
    this.formPerfil.reset({ nome: '', descricao: '' });
    this.menusMarcados.set([]);
    this.perfilEditado.set('novo');
  }

  protected editarPerfil(p: Perfil): void {
    this.formPerfil.reset({ nome: p.nome, descricao: p.descricao ?? '' });
    this.menusMarcados.set([...p.menus]);
    this.perfilEditado.set(p);
  }

  protected alternarMenu(chave: ChaveMenu, marcado: boolean): void {
    this.menusMarcados.update((atual) => (marcado ? [...atual, chave] : atual.filter((m) => m !== chave)));
  }

  protected salvarPerfil(): void {
    if (this.formPerfil.invalid) {
      this.formPerfil.markAllAsTouched();
      return;
    }
    if (this.menusMarcados().length === 0) {
      this.mensagens.aviso('Marque pelo menos um menu para o perfil.');
      return;
    }
    const editado = this.perfilEditado();
    const dados = { ...this.formPerfil.getRawValue(), menus: this.menusMarcados() };
    const pedido = editado === 'novo' ? this.service.criarPerfil(dados) : this.service.atualizarPerfil(editado!.id, dados);

    this.salvando.set(true);
    pedido.subscribe({
      next: () => {
        this.salvando.set(false);
        this.mensagens.sucesso(editado === 'novo' ? 'Perfil criado.' : 'Perfil atualizado.');
        this.perfilEditado.set(null);
        this.carregar();
        // Se for o meu perfil, o menu lateral muda na hora
        this.auth.atualizarSessao().subscribe({ error: () => undefined });
      },
      error: (m: string) => {
        this.salvando.set(false);
        this.mensagens.erro(m);
      },
    });
  }

  protected excluirPerfil(p: Perfil): void {
    if (!confirm(`Excluir o perfil "${p.nome}"?`)) return;
    this.service.excluirPerfil(p.id).subscribe({
      next: () => {
        this.mensagens.sucesso('Perfil excluído.');
        this.carregar();
      },
      error: (m: string) => this.mensagens.erro(m),
    });
  }

}
