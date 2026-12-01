<template>
  <div>
    <CabecalhoPagina titulo="Alunos" subtitulo="Alunos cadastrados na biblioteca">
      <RouterLink to="/usuarios/novo" class="btn btn-primary"><i class="mdi mdi-plus"></i> Cadastrar Aluno</RouterLink>
    </CabecalhoPagina>

    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por nome, matrícula ou e-mail" />
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr>
                <th>Nome</th>
                <th>Matrícula</th>
                <th>Telefone</th>
                <th class="col-num">Empréstimos ativos</th>
                <th class="col-num">Penalidade</th>
                <th class="col-acoes text-right">Ações</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="u in visiveis" :key="u.id">
                <td>{{ u.nome }}</td>
                <td>{{ u.matricula }}</td>
                <td>{{ telefone(u.telefone) }}</td>
                <td class="col-num">{{ u.emprestimosAtivos }}</td>
                <td class="col-num">
                  <span v-if="u.penalidadeAtiva" class="badge badge-outline-danger">até {{ data(u.penalidadeAte) }}</span>
                  <span v-else class="text-muted">-</span>
                </td>
                <td class="col-acoes">
                  <BotoesAcao @ver="abrir(u)" @editar="router.push(`/usuarios/${u.id}/editar`)" @excluir="excluir(u)" />
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">Nenhum aluno encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>

    <ModalJanela :aberto="!!selecionado" titulo="Detalhes do Aluno" tamanho="lg" @fechar="selecionado = null">
      <template v-if="selecionado">
        <div class="row">
          <div class="col-md-6"><p class="text-muted mb-1">Nome</p><p>{{ selecionado.nome }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">Matrícula</p><p>{{ selecionado.matricula }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">E-mail</p><p>{{ selecionado.email }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">Telefone</p><p>{{ telefone(selecionado.telefone) }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">Cadastrado em</p><p>{{ dataHora(selecionado.dataCadastro) }}</p></div>
          <div class="col-md-6">
            <p class="text-muted mb-1">Penalidade</p>
            <p>{{ selecionado.penalidadeAtiva ? `Ativa até ${data(selecionado.penalidadeAte)}` : 'Nenhuma' }}</p>
          </div>
        </div>
        <h5 class="mt-3">Empréstimos</h5>
        <div v-if="historico.length" class="table-responsive">
          <table class="table table-sm">
            <thead>
              <tr><th>Livro</th><th>Exemplar</th><th>Data</th><th>Prevista</th><th>Devolução</th><th>Situação</th></tr>
            </thead>
            <tbody>
              <tr v-for="e in historico" :key="e.id">
                <td>{{ e.livro }}</td>
                <td>{{ e.codigoExemplar }}</td>
                <td>{{ data(e.dataEmprestimo) }}</td>
                <td>{{ data(e.dataPrevista) }}</td>
                <td>{{ data(e.dataDevolucao) }}</td>
                <td><SeloSituacao :valor="e.situacao" /></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-else class="text-muted">Nenhum empréstimo registrado.</p>
      </template>
      <template #rodape>
        <button class="btn btn-secondary" @click="selecionado = null"><i class="mdi mdi-arrow-left"></i> Voltar</button>
        <RouterLink v-if="selecionado" :to="`/usuarios/${selecionado.id}/editar`" class="btn btn-primary">Editar</RouterLink>
      </template>
    </ModalJanela>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import ModalJanela from '@/components/ModalJanela.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import SeloSituacao from '@/components/SeloSituacao.vue'
import { api } from '@/services/api'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { data, dataHora, telefone } from '@/utils/formatos'
import { usePaginacao } from '@/utils/paginacao'
import type { Emprestimo, Usuario } from '@/types'

const router = useRouter()
const usuarios = ref<Usuario[]>([])
const busca = ref('')
const carregando = ref(true)
const selecionado = ref<Usuario | null>(null)
const historico = ref<Emprestimo[]>([])

const filtrados = computed(() => {
  const t = busca.value.trim().toLowerCase()
  return usuarios.value.filter((u) => !t || [u.nome, u.matricula, u.email].some((c) => c.toLowerCase().includes(t)))
})
const { pagina, totalPaginas, visiveis } = usePaginacao(filtrados)

async function carregar() {
  try {
    usuarios.value = (await api.get<Usuario[]>('/usuarios')).data
  } catch (e) {
    erro(e, 'Erro ao carregar alunos')
  } finally {
    carregando.value = false
  }
}

async function abrir(u: Usuario) {
  selecionado.value = u
  historico.value = []
  try {
    historico.value = (await api.get<Emprestimo[]>('/emprestimos', { params: { usuarioId: u.id } })).data
  } catch (e) {
    erro(e)
  }
}

async function excluir(u: Usuario) {
  if (!(await confirmar('Excluir aluno?', `Deseja excluir "${u.nome}"?`, 'Excluir', true))) return
  try {
    await api.delete(`/usuarios/${u.id}`)
    usuarios.value = usuarios.value.filter((x) => x.id !== u.id)
    sucesso('Aluno excluído')
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}

onMounted(carregar)
</script>
