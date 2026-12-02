export interface Funcionario {
  id: number
  nome: string
  cpf: string
  dataAdmissao: string
  telefone: string
  email: string
  ativo: boolean
}

export interface Usuario {
  id: number
  nome: string
  email: string
  matricula: string
  telefone: string
  dataCadastro: string
  emprestimosAtivos: number
  penalidadeAtiva: boolean
  penalidadeAte: string | null
  emprestimosAtrasados: number
}

export interface Genero {
  id: number
  nome: string
  totalLivros: number
}

export interface Localizacao {
  id: number
  setor: string
  estante: number
  prateleira: number
  totalExemplares: number
}

export interface Livro {
  id: number
  titulo: string
  autor: string
  editora: string
  sinopse: string | null
  anoPublicacao: number
  isbn: string
  generoId: number
  genero: string
  dataCadastro: string
  totalExemplares: number
  disponiveis: number
}

export interface Exemplar {
  id: number
  codigo: string
  livroId: number
  livro: string
  localizacaoId: number
  localizacao: string
  statusId: number
  status: string
  aquisicaoId: number | null
  aquisicao: string | null
  dataCadastro: string
}

export interface Historico {
  id: number
  data: string
  statusAnterior: string | null
  statusNovo: string
  descricao: string | null
  funcionario: string
}

export interface Status {
  id: number
  nome: string
}

export interface Fornecedor {
  id: number
  tipoPessoa: 'PF' | 'PJ'
  cpfCnpj: string
  nome: string
  telefone: string
  email: string
  totalAquisicoes: number
}

export interface Doador {
  id: number
  tipoPessoa: 'PF' | 'PJ'
  cpfCnpj: string
  nome: string
  telefone: string | null
  email: string | null
  usuarioId: number | null
  usuarioNome: string | null
  usuarioMatricula: string | null
  totalAquisicoes: number
}

export interface AquisicaoResumo {
  id: number
  tipo: 'Compra' | 'Doacao'
  data: string
  origem: string
  origemDocumento: string | null
  totalPrevisto: number
  totalLancado: number
  valor: number | null
}

export interface ItemAquisicao {
  id: number
  livroId: number
  livro: string
  isbn: string
  quantidade: number
  lancados: number
}

export interface Aquisicao {
  id: number
  tipo: 'Compra' | 'Doacao'
  data: string
  modalidadeCompra: string | null
  numeroProcesso: string | null
  valor: number | null
  observacao: string | null
  fornecedorId: number | null
  fornecedor: string | null
  doadorId: number | null
  doador: string | null
  origemDocumento: string | null
  origemTelefone: string | null
  funcionario: string
  itens: ItemAquisicao[]
  exemplares: Exemplar[]
}

export interface Penalidade {
  diasAtraso: number
  diasPenalidade: number
  dataInicio: string
  dataFim: string
}

export interface Emprestimo {
  id: number
  dataEmprestimo: string
  dataPrevista: string
  dataDevolucao: string | null
  situacao: 'Ativo' | 'Vencido' | 'Devolvido'
  diasAtraso: number
  usuarioId: number
  usuario: string
  matricula: string
  exemplarId: number
  codigoExemplar: string
  livroId: number
  livro: string
  funcionario: string
  penalidade: Penalidade | null
}

export interface Dashboard {
  usuarios: number
  livros: number
  exemplares: number
  emprestimosAbertos: number
  atrasados: number
  ultimosAtrasados: Emprestimo[]
  generos: { genero: string; total: number }[]
}

export interface Relatorio {
  titulo: string
  colunas: string[]
  linhas: string[][]
}
