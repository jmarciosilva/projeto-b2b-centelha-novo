import { CommonModule, registerLocaleData } from '@angular/common';
import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import localePt from '@angular/common/locales/pt';

import { Marca, SalvarMarcaRequest } from './models/marca.model';
import { SalvarUsuarioRequest, SituacaoUsuario, TipoUsuario, Usuario } from './models/usuario.model';
import { MarcasService } from './services/marcas.service';
import { UsuariosService } from './services/usuarios.service';

registerLocaleData(localePt);

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  readonly situacaoUsuario = SituacaoUsuario;

  readonly tiposUsuario = [
    { valor: TipoUsuario.Admin, rotulo: 'Admin' },
    { valor: TipoUsuario.BackOffice, rotulo: 'BackOffice' },
    { valor: TipoUsuario.Cliente, rotulo: 'Cliente' },
    { valor: TipoUsuario.Coordenador, rotulo: 'Coordenador' },
    { valor: TipoUsuario.Gerente, rotulo: 'Gerente' },
    { valor: TipoUsuario.Representante, rotulo: 'Representante' }
  ];

  moduloAtual: 'usuarios' | 'marcas' = 'usuarios';
  telaAtual: 'lista' | 'formulario' = 'lista';
  modoFormulario: 'cadastro' | 'edicao' | 'visualizacao' = 'cadastro';

  usuarios: Usuario[] = [];
  marcas: Marca[] = [];
  carregando = false;
  salvando = false;
  excluindo = false;
  mensagemErro = '';
  mensagemSucesso = '';

  usuarioSelecionadoId: string | null = null;
  marcaSelecionadaId: string | null = null;
  usuarioParaExcluir: Usuario | null = null;
  marcaParaExcluir: Marca | null = null;

  filtroControl = new FormControl('', { nonNullable: true });

  usuarioForm = new FormGroup({
    login: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(3), Validators.pattern(/^[a-zA-Z0-9._-]+$/)]
    }),
    nome: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(3)] }),
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    telefoneCelular: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(14)] }),
    tipoUsuario: new FormControl<TipoUsuario>(TipoUsuario.Representante, { nonNullable: true, validators: [Validators.required] }),
    situacao: new FormControl<SituacaoUsuario>(SituacaoUsuario.Ativo, { nonNullable: true, validators: [Validators.required] })
  });

  marcaForm = new FormGroup({
    nome: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(2)] }),
    codigoErp: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(2)] }),
    chave: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2), Validators.pattern(/^[a-zA-Z0-9_-]+$/)]
    }),
    markupPadraoColecao: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
    markupPadraoEstoque: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
    valorMinimoPedido: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
    parcelaMinima: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
    quantidadeMinima: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] })
  });

  constructor(
    private readonly usuariosService: UsuariosService,
    private readonly marcasService: MarcasService
  ) {
    this.carregarUsuarios();
  }

  get usuariosFiltrados(): Usuario[] {
    const termo = this.filtroControl.value.trim().toLowerCase();

    if (!termo) {
      return this.usuarios;
    }

    return this.usuarios.filter(usuario =>
      usuario.login.toLowerCase().includes(termo) ||
      usuario.nome.toLowerCase().includes(termo) ||
      usuario.email.toLowerCase().includes(termo) ||
      this.obterTipoUsuario(usuario.tipoUsuario).toLowerCase().includes(termo)
    );
  }

  get marcasFiltradas(): Marca[] {
    const termo = this.filtroControl.value.trim().toLowerCase();

    if (!termo) {
      return this.marcas;
    }

    return this.marcas.filter(marca =>
      marca.nome.toLowerCase().includes(termo) ||
      marca.codigoErp.toLowerCase().includes(termo) ||
      marca.chave.toLowerCase().includes(termo)
    );
  }

  abrirModulo(modulo: 'usuarios' | 'marcas'): void {
    this.moduloAtual = modulo;
    this.telaAtual = 'lista';
    this.modoFormulario = 'cadastro';
    this.filtroControl.setValue('');
    this.mensagemErro = '';
    this.mensagemSucesso = '';
    this.usuarioParaExcluir = null;
    this.marcaParaExcluir = null;

    if (modulo === 'usuarios') {
      this.carregarUsuarios();
      return;
    }

    this.carregarMarcas();
  }

  carregarUsuarios(): void {
    this.carregando = true;
    this.mensagemErro = '';

    this.usuariosService.listar().subscribe({
      next: usuarios => {
        this.usuarios = usuarios;
        this.carregando = false;
      },
      error: () => {
        this.mensagemErro = 'Não foi possível carregar os usuários.';
        this.carregando = false;
      }
    });
  }

  carregarMarcas(): void {
    this.carregando = true;
    this.mensagemErro = '';

    this.marcasService.listar().subscribe({
      next: marcas => {
        this.marcas = marcas;
        this.carregando = false;
      },
      error: () => {
        this.mensagemErro = 'Não foi possível carregar as marcas.';
        this.carregando = false;
      }
    });
  }

  novoUsuario(): void {
    this.limparFormularioUsuario();
    this.moduloAtual = 'usuarios';
    this.modoFormulario = 'cadastro';
    this.usuarioForm.enable();
    this.telaAtual = 'formulario';
  }

  novaMarca(): void {
    this.limparFormularioMarca();
    this.moduloAtual = 'marcas';
    this.modoFormulario = 'cadastro';
    this.marcaForm.enable();
    this.telaAtual = 'formulario';
  }

  voltarParaLista(): void {
    this.telaAtual = 'lista';
    this.limparFormularioUsuario();
    this.limparFormularioMarca();
  }

  salvarUsuario(): void {
    if (this.modoFormulario === 'visualizacao') {
      return;
    }

    if (this.usuarioForm.invalid) {
      this.usuarioForm.markAllAsTouched();
      return;
    }

    this.salvando = true;
    this.mensagemErro = '';
    this.mensagemSucesso = '';

    const request = this.usuarioForm.getRawValue() satisfies SalvarUsuarioRequest;
    const operacao$ = this.usuarioSelecionadoId
      ? this.usuariosService.atualizar(this.usuarioSelecionadoId, request)
      : this.usuariosService.criar(request);

    operacao$.subscribe({
      next: () => {
        this.mensagemSucesso = this.usuarioSelecionadoId ? 'Usuário atualizado.' : 'Usuário cadastrado.';
        this.salvando = false;
        this.limparFormularioUsuario();
        this.telaAtual = 'lista';
        this.carregarUsuarios();
      },
      error: erro => {
        this.mensagemErro = erro?.error?.mensagem ?? 'Não foi possível salvar o usuário.';
        this.salvando = false;
      }
    });
  }

  salvarMarca(): void {
    if (this.modoFormulario === 'visualizacao') {
      return;
    }

    if (this.marcaForm.invalid) {
      this.marcaForm.markAllAsTouched();
      return;
    }

    this.salvando = true;
    this.mensagemErro = '';
    this.mensagemSucesso = '';

    const valores = this.marcaForm.getRawValue();
    const request: SalvarMarcaRequest = {
      ...valores,
      markupPadraoColecao: Number(valores.markupPadraoColecao),
      markupPadraoEstoque: Number(valores.markupPadraoEstoque),
      valorMinimoPedido: Number(valores.valorMinimoPedido),
      parcelaMinima: Number(valores.parcelaMinima),
      quantidadeMinima: Number(valores.quantidadeMinima)
    };
    const operacao$ = this.marcaSelecionadaId
      ? this.marcasService.atualizar(this.marcaSelecionadaId, request)
      : this.marcasService.criar(request);

    operacao$.subscribe({
      next: () => {
        this.mensagemSucesso = this.marcaSelecionadaId ? 'Marca atualizada.' : 'Marca cadastrada.';
        this.salvando = false;
        this.limparFormularioMarca();
        this.telaAtual = 'lista';
        this.carregarMarcas();
      },
      error: erro => {
        this.mensagemErro = erro?.error?.mensagem ?? 'Não foi possível salvar a marca.';
        this.salvando = false;
      }
    });
  }

  editarUsuario(usuario: Usuario): void {
    this.preencherFormularioUsuario(usuario);
    this.moduloAtual = 'usuarios';
    this.modoFormulario = 'edicao';
    this.usuarioForm.enable();
    this.telaAtual = 'formulario';
  }

  visualizarUsuario(usuario: Usuario): void {
    this.preencherFormularioUsuario(usuario);
    this.moduloAtual = 'usuarios';
    this.modoFormulario = 'visualizacao';
    this.usuarioForm.disable();
    this.telaAtual = 'formulario';
  }

  editarMarca(marca: Marca): void {
    this.preencherFormularioMarca(marca);
    this.moduloAtual = 'marcas';
    this.modoFormulario = 'edicao';
    this.marcaForm.enable();
    this.telaAtual = 'formulario';
  }

  visualizarMarca(marca: Marca): void {
    this.preencherFormularioMarca(marca);
    this.moduloAtual = 'marcas';
    this.modoFormulario = 'visualizacao';
    this.marcaForm.disable();
    this.telaAtual = 'formulario';
  }

  alternarSituacao(usuario: Usuario): void {
    const novaSituacao = usuario.situacao === SituacaoUsuario.Ativo
      ? SituacaoUsuario.Inativo
      : SituacaoUsuario.Ativo;

    this.usuariosService.atualizarSituacao(usuario.id, novaSituacao).subscribe({
      next: () => this.carregarUsuarios(),
      error: () => {
        this.mensagemErro = 'Não foi possível alterar a situação do usuário.';
      }
    });
  }

  abrirModalExclusaoUsuario(usuario: Usuario): void {
    this.usuarioParaExcluir = usuario;
    this.marcaParaExcluir = null;
    this.mensagemErro = '';
    this.mensagemSucesso = '';
  }

  abrirModalExclusaoMarca(marca: Marca): void {
    this.marcaParaExcluir = marca;
    this.usuarioParaExcluir = null;
    this.mensagemErro = '';
    this.mensagemSucesso = '';
  }

  fecharModalExclusao(): void {
    if (this.excluindo) {
      return;
    }

    this.usuarioParaExcluir = null;
    this.marcaParaExcluir = null;
  }

  confirmarExclusao(): void {
    if (this.usuarioParaExcluir) {
      this.excluirUsuarioConfirmado();
      return;
    }

    if (this.marcaParaExcluir) {
      this.excluirMarcaConfirmada();
    }
  }

  alternarSituacaoFormulario(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.usuarioForm.controls.situacao.setValue(input.checked ? SituacaoUsuario.Ativo : SituacaoUsuario.Inativo);
  }

  aplicarMascaraTelefone(event: Event): void {
    const input = event.target as HTMLInputElement;
    const telefoneFormatado = this.formatarTelefone(input.value);

    input.value = telefoneFormatado;
    this.usuarioForm.controls.telefoneCelular.setValue(telefoneFormatado);
  }

  sugerirChaveMarca(): void {
    const nome = this.marcaForm.controls.nome.value;
    const chaveAtual = this.marcaForm.controls.chave.value;

    if (chaveAtual) {
      return;
    }

    this.marcaForm.controls.chave.setValue(this.gerarChave(nome));
  }

  obterLoginUsuario(usuario: Usuario): string {
    return usuario.login;
  }

  obterTipoUsuario(tipoUsuario: TipoUsuario): string {
    return this.tiposUsuario.find(tipo => tipo.valor === tipoUsuario)?.rotulo ?? 'Não informado';
  }

  obterSituacaoUsuario(situacao: SituacaoUsuario): string {
    return situacao === SituacaoUsuario.Ativo ? 'Ativo' : 'Inativo';
  }

  obterUltimoAcesso(usuario: Usuario): string {
    return usuario.atualizadoEmUtc ?? usuario.criadoEmUtc;
  }

  obterClassePerfil(tipoUsuario: TipoUsuario): string {
    if (tipoUsuario === TipoUsuario.Admin) {
      return 'pill--admin';
    }

    if (tipoUsuario === TipoUsuario.BackOffice || tipoUsuario === TipoUsuario.Representante) {
      return 'pill--operator';
    }

    return 'pill--user';
  }

  formatarTelefone(valor: string): string {
    const digitos = valor.replace(/\D/g, '').slice(0, 11);

    if (digitos.length <= 2) {
      return digitos ? `(${digitos}` : '';
    }

    if (digitos.length <= 7) {
      return `(${digitos.slice(0, 2)})${digitos.slice(2)}`;
    }

    return `(${digitos.slice(0, 2)})${digitos.slice(2, 7)}-${digitos.slice(7)}`;
  }

  private excluirUsuarioConfirmado(): void {
    if (!this.usuarioParaExcluir) {
      return;
    }

    this.excluindo = true;

    this.usuariosService.excluir(this.usuarioParaExcluir.id).subscribe({
      next: () => {
        this.mensagemSucesso = 'Usuário excluído.';
        this.excluindo = false;
        this.usuarioParaExcluir = null;
        this.carregarUsuarios();
      },
      error: () => {
        this.mensagemErro = 'Não foi possível excluir o usuário.';
        this.excluindo = false;
      }
    });
  }

  private excluirMarcaConfirmada(): void {
    if (!this.marcaParaExcluir) {
      return;
    }

    this.excluindo = true;

    this.marcasService.excluir(this.marcaParaExcluir.id).subscribe({
      next: () => {
        this.mensagemSucesso = 'Marca excluída.';
        this.excluindo = false;
        this.marcaParaExcluir = null;
        this.carregarMarcas();
      },
      error: () => {
        this.mensagemErro = 'Não foi possível excluir a marca.';
        this.excluindo = false;
      }
    });
  }

  private limparFormularioUsuario(): void {
    this.usuarioSelecionadoId = null;
    this.modoFormulario = 'cadastro';
    this.usuarioForm.enable();
    this.usuarioForm.reset({
      login: '',
      nome: '',
      email: '',
      telefoneCelular: '',
      tipoUsuario: TipoUsuario.Representante,
      situacao: SituacaoUsuario.Ativo
    });
  }

  private limparFormularioMarca(): void {
    this.marcaSelecionadaId = null;
    this.modoFormulario = 'cadastro';
    this.marcaForm.enable();
    this.marcaForm.reset({
      nome: '',
      codigoErp: '',
      chave: '',
      markupPadraoColecao: 0,
      markupPadraoEstoque: 0,
      valorMinimoPedido: 0,
      parcelaMinima: 0,
      quantidadeMinima: 0
    });
  }

  private preencherFormularioUsuario(usuario: Usuario): void {
    this.usuarioSelecionadoId = usuario.id;
    this.mensagemErro = '';
    this.mensagemSucesso = '';
    this.usuarioForm.setValue({
      login: usuario.login,
      nome: usuario.nome,
      email: usuario.email,
      telefoneCelular: this.formatarTelefone(usuario.telefoneCelular),
      tipoUsuario: usuario.tipoUsuario,
      situacao: usuario.situacao
    });
  }

  private preencherFormularioMarca(marca: Marca): void {
    this.marcaSelecionadaId = marca.id;
    this.mensagemErro = '';
    this.mensagemSucesso = '';
    this.marcaForm.setValue({
      nome: marca.nome,
      codigoErp: marca.codigoErp,
      chave: marca.chave,
      markupPadraoColecao: marca.markupPadraoColecao,
      markupPadraoEstoque: marca.markupPadraoEstoque,
      valorMinimoPedido: marca.valorMinimoPedido,
      parcelaMinima: marca.parcelaMinima,
      quantidadeMinima: marca.quantidadeMinima
    });
  }

  private gerarChave(nome: string): string {
    return nome
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .replace(/[^a-zA-Z0-9]+/g, '_')
      .replace(/^_+|_+$/g, '')
      .toLowerCase();
  }
}
