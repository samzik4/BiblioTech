<template>
  <div>
    <CabecalhoPagina titulo="Doadores" subtitulo="Pessoas e instituições que doaram livros">
      <RouterLink to="/doadores/novo" class="btn btn-primary"><i class="mdi mdi-plus"></i> Cadastrar Doador</RouterLink>
    </CabecalhoPagina>
    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por nome, CPF ou CNPJ" />
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Nome</th><th>CPF/CNPJ</th><th>Telefone</th><th>Aluno vinculado</th><th class="col-num">Doações</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="d in visiveis" :key="d.id">
                <td>{{ d.nome }}</td>
                <td>{{ documento(d.cpfCnpj) }}</td>
                <td>{{ d.telefone ? telefone(d.telefone) : '-' }}</td>
                <td>{{ d.usuarioNome ? `${d.usuarioNome} (${d.usuarioMatricula})` : '-' }}</td>
                <td class="col-num">{{ d.totalAquisicoes }}</td>
                <td class="col-acoes"><BotoesAcao @ver="abrir(d)" @editar="router.push(`/doadores/${d.id}/editar`)" @excluir="excluir(d)" /></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">Nenhum doador encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>

    <ModalJanela :aberto="!!selecionado" titulo="Detalhes do Doador" tamanho="lg" @fechar="selecionado = null">
      <template v-if="selecionado">
        <div class="row">
          <div class="col-md-6"><p class="text-muted mb-1">Nome</p><p>{{ selecionado.nome }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">{{ selecionado.tipoPessoa === 'PJ' ? 'CNPJ' : 'CPF' }}</p><p>{{ documento(selecionado.cpfCnpj) }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">Telefone</p><p>{{ selecionado.telefone ? telefone(selecionado.telefone) : '-' }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">E-mail</p><p>{{ selecionado.email ?? '-' }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">Usuário vinculado</p><p>{{ selecionado.usuarioNome ?? '-' }}</p></div>
        </div>
        <h5 class="mt-2">Doações</h5>
        <table v-if="aquisicoes.length" class="table table-sm">
          <thead><tr><th>Nº</th><th>Data</th><th>Exemplares</th><th></th></tr></thead>
          <tbody>
            <tr v-for="a in aquisicoes" :key="a.id">
              <td>#{{ a.id }}</td>
              <td>{{ data(a.data) }}</td>
              <td>{{ a.totalLancado }} / {{ a.totalPrevisto }}</td>
              <td class="text-right"><RouterLink :to="`/aquisicoes/${a.id}`">Ver</RouterLink></td>
            </tr>
          </tbody>
        </table>
        <p v-else class="text-muted">Nenhuma doação registrada.</p>
      </template>
      <template #rodape>
        <button class="btn btn-secondary" @click="selecionado = null"><i class="mdi mdi-arrow-left"></i> Voltar</button>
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
import { api } from '@/services/api'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { data, digitos, documento, telefone } from '@/utils/formatos'
import { usePaginacao } from '@/utils/paginacao'
import type { AquisicaoResumo, Doador } from '@/types'

const router = useRouter()
const doadores = ref<Doador[]>([])
const busca = ref('')
const carregando = ref(true)
const selecionado = ref<Doador | null>(null)
const aquisicoes = ref<AquisicaoResumo[]>([])

const filtrados = computed(() => {
  const t = busca.value.trim().toLowerCase()
  const d = digitos(t)
  return doadores.value.filter((x) => !t || x.nome.toLowerCase().includes(t) || (d && x.cpfCnpj.includes(d)))
})
const { pagina, totalPaginas, visiveis } = usePaginacao(filtrados)

onMounted(async () => {
  try {
    doadores.value = (await api.get<Doador[]>('/doadores')).data
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
})

async function abrir(d: Doador) {
  selecionado.value = d
  aquisicoes.value = (await api.get<AquisicaoResumo[]>('/aquisicoes', { params: { doadorId: d.id } })).data
}

async function excluir(d: Doador) {
  if (!(await confirmar('Excluir doador?', `Deseja excluir "${d.nome}"?`, 'Excluir', true))) return
  try {
    await api.delete(`/doadores/${d.id}`)
    doadores.value = doadores.value.filter((x) => x.id !== d.id)
    sucesso('Doador excluído')
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}
</script>
