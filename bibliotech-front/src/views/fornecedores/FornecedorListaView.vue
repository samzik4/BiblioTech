<template>
  <div>
    <CabecalhoPagina titulo="Fornecedores" subtitulo="Fornecedores vinculados às compras da biblioteca">
      <RouterLink to="/fornecedores/novo" class="btn btn-primary"><i class="mdi mdi-plus"></i> Cadastrar Fornecedor</RouterLink>
    </CabecalhoPagina>
    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por nome, CPF ou CNPJ" />
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Nome</th><th>CPF/CNPJ</th><th>Telefone</th><th>E-mail</th><th class="col-num">Aquisições</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="f in visiveis" :key="f.id">
                <td>{{ f.nome }}</td>
                <td>{{ documento(f.cpfCnpj) }}</td>
                <td>{{ telefone(f.telefone) }}</td>
                <td>{{ f.email }}</td>
                <td class="col-num">{{ f.totalAquisicoes }}</td>
                <td class="col-acoes"><BotoesAcao @ver="abrir(f)" @editar="router.push(`/fornecedores/${f.id}/editar`)" @excluir="excluir(f)" /></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">Nenhum fornecedor encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>

    <ModalJanela :aberto="!!selecionado" titulo="Detalhes do Fornecedor" tamanho="lg" @fechar="selecionado = null">
      <template v-if="selecionado">
        <div class="row">
          <div class="col-md-6"><p class="text-muted mb-1">Nome</p><p>{{ selecionado.nome }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">{{ selecionado.tipoPessoa === 'PJ' ? 'CNPJ' : 'CPF' }}</p><p>{{ documento(selecionado.cpfCnpj) }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">Telefone</p><p>{{ telefone(selecionado.telefone) }}</p></div>
          <div class="col-md-6"><p class="text-muted mb-1">E-mail</p><p>{{ selecionado.email }}</p></div>
        </div>
        <h5 class="mt-2">Aquisições relacionadas</h5>
        <table v-if="aquisicoes.length" class="table table-sm">
          <thead><tr><th>Nº</th><th>Data</th><th>Exemplares</th><th>Valor</th><th></th></tr></thead>
          <tbody>
            <tr v-for="a in aquisicoes" :key="a.id">
              <td>#{{ a.id }}</td>
              <td>{{ data(a.data) }}</td>
              <td>{{ a.totalLancado }} / {{ a.totalPrevisto }}</td>
              <td>{{ moeda(a.valor) }}</td>
              <td class="text-right"><RouterLink :to="`/aquisicoes/${a.id}`">Ver</RouterLink></td>
            </tr>
          </tbody>
        </table>
        <p v-else class="text-muted">Nenhuma aquisição registrada.</p>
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
import { data, digitos, documento, moeda, telefone } from '@/utils/formatos'
import { usePaginacao } from '@/utils/paginacao'
import type { AquisicaoResumo, Fornecedor } from '@/types'

const router = useRouter()
const fornecedores = ref<Fornecedor[]>([])
const busca = ref('')
const carregando = ref(true)
const selecionado = ref<Fornecedor | null>(null)
const aquisicoes = ref<AquisicaoResumo[]>([])

const filtrados = computed(() => {
  const t = busca.value.trim().toLowerCase()
  const d = digitos(t)
  return fornecedores.value.filter((f) => !t || f.nome.toLowerCase().includes(t) || (d && f.cpfCnpj.includes(d)))
})
const { pagina, totalPaginas, visiveis } = usePaginacao(filtrados)

onMounted(async () => {
  try {
    fornecedores.value = (await api.get<Fornecedor[]>('/fornecedores')).data
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
})

async function abrir(f: Fornecedor) {
  selecionado.value = f
  aquisicoes.value = (await api.get<AquisicaoResumo[]>('/aquisicoes', { params: { fornecedorId: f.id } })).data
}

async function excluir(f: Fornecedor) {
  if (!(await confirmar('Excluir fornecedor?', `Deseja excluir "${f.nome}"?`, 'Excluir', true))) return
  try {
    await api.delete(`/fornecedores/${f.id}`)
    fornecedores.value = fornecedores.value.filter((x) => x.id !== f.id)
    sucesso('Fornecedor excluído')
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}
</script>
