export interface RedesSociais {
  instagram?: string;
  facebook?: string;
  twitter?: string;
  linkedIn?: string;
  youtube?: string;
}

export type StatusFuncionamento = 'Ativa' | 'EmReforma' | 'Planeada';

export interface GaleriaFoto {
  id: string;
  url: string;
  legenda?: string;
  comunidadeId: string;
}

export interface UnidadeIgreja {
  id: string;
  comunidadeId: string;
  tipoUnidade: string;
  nome: string;
  liderResponsavel?: string;
  enderecoUnidade?: string;
  latitude: number;
  longitude: number;
  qtdMembros: number;
  horarioCultosJson?: string;
}

export interface Comunidade {
  id: string;
  nome: string;
  slogan?: string;
  descricao?: string;
  qtdPastores: number;
  qtdProfetas: number;
  qtdMembros: number;
  capacidadeAssentos: number;
  enderecoCompleto?: string;
  latitude: number;
  longitude: number;
  status: StatusFuncionamento;
  redesSociaisJson?: string;
  qrCodeDizimosUrl?: string;
  dataCriacao: string;
  unidades: UnidadeIgreja[];
  fotos: GaleriaFoto[];
}

export interface CriarComunidadeDto {
  nome: string;
  slogan?: string;
  descricao?: string;
  qtdPastores: number;
  qtdProfetas: number;
  qtdMembros: number;
  capacidadeAssentos: number;
  enderecoCompleto?: string;
  latitude: number;
  longitude: number;
  status: StatusFuncionamento;
  redesSociaisJson?: string;
  qrCodeDizimosUrl?: string;
}



export interface MembroLideranca {
  id: string;
  nome: string;
  cargo: string;
  ordemExibicao: number;
  fotoUrl?: string;
  biografiaCurta?: string;
  redesSociais?: RedesSociais;
}

export interface Rubrica {
  id: string;
  titulo: string;
  conteudo: string;
  referenciaBiblica?: string;
  dataPublicacao: string;
  categoria?: string;
  ativo: boolean;
}

export interface RubricaResumo {
  id: string;
  titulo: string;
  resumoConteudo: string;
  referenciaBiblica?: string;
  dataPublicacao: string;
  categoria?: string;
}

export interface RubricasPaginadas {
  items: RubricaResumo[];
  totalItens: number;
  paginaAtual: number;
  totalPaginas: number;
}

export interface Evento {
  id: string;
  titulo: string;
  descricao?: string;
  dataInicio: string;
  dataFim?: string;
  local?: string;
  recorrente: boolean;
}

export interface PedidoOracao {
  nomeSolicitante: string;
  pedido: string;
  email?: string;
}
