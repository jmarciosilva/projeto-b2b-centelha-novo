export enum TipoUsuario {
  Admin = 1,
  BackOffice = 2,
  Cliente = 3,
  Coordenador = 4,
  Gerente = 5,
  Representante = 6
}

export enum SituacaoUsuario {
  Ativo = 1,
  Inativo = 2
}

export interface Usuario {
  id: string;
  login: string;
  nome: string;
  email: string;
  telefoneCelular: string;
  tipoUsuario: TipoUsuario;
  situacao: SituacaoUsuario;
  criadoEmUtc: string;
  atualizadoEmUtc?: string | null;
}

export interface SalvarUsuarioRequest {
  login: string;
  nome: string;
  email: string;
  telefoneCelular: string;
  tipoUsuario: TipoUsuario;
  situacao: SituacaoUsuario;
}
