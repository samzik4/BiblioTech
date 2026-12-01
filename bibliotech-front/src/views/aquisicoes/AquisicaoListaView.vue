<template>
  <div>
    <CabecalhoPagina titulo="Consultar Aquisição" subtitulo="Entradas de livros por compra ou doação">
      <RouterLink to="/aquisicoes/nova" class="btn btn-primary"><i class="mdi mdi-plus"></i> Registrar Aquisição</RouterLink>
    </CabecalhoPagina>
    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por fornecedor, doador, processo ou livro">
          <CampoSelect
            v-model="tipo"
            :opcoes="[
              { valor: '', rotulo: 'Todos os tipos' },
              { valor: 'Compra', rotulo: 'Compra' },
              { valor: 'Doacao', rotulo: 'Doação' },
            ]"
          />
        </FiltroBusca>
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Origem</th><th class="col-num">Nº</th><th class="col-num">Data</th><th class="col-num">Tipo</th><th class="col-num">Exemplares lançados</th><th class="col-num">Valor</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="a in visiveis" :key="a.id">
                <td>{{ a.origem }}</td>
                <td class="col-num">#{{ a.id }}</td>
                <td class="col-num">{{ data(a.data) }}</td>
                <td class="col-num"><SeloSituacao :valor="a.tipo" /></td>
                <td class="col-num" :class="a.totalLancado < a.totalPrevisto ? 'text-warning' : 'text-success'">{{ a.totalLancado }} / {{ a.totalPrevisto }}</td>
                <td class="col-num">{{ moeda(a.valor) }}</td>
                <td class="col-acoes">
                  <BotoesAcao gerenciar @ver="router.push(`/aquisicoes/${a.id}`)" @editar="router.push(`/aquisicoes/${a.id}/editar`)" @excluir="excluir(a)" />
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !aquisicoes.length" class="vazio">Nenhuma aquisição encontrada.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import SeloSituacao from '@/components/SeloSituacao.vue'
import { api } from '@/services/api'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { data, moeda } from '@/utils/formatos'
import { usePaginacao } from '@/utils/paginacao'
import type { AquisicaoResumo } from '@/types'

const router = useRouter()
const aquisicoes = ref<AquisicaoResumo[]>([])
const busca = ref('')
const tipo = ref('')
const carregando = ref(true)
const { pagina, totalPaginas, visiveis } = usePaginacao(aquisicoes)

async function carregar() {
  try {
    aquisicoes.value = (await api.get<AquisicaoResumo[]>('/aquisicoes', { params: { tipo: tipo.value || undefined, busca: busca.value || undefined } })).data
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
}

async function excluir(a: AquisicaoResumo) {
  if (!(await confirmar('Excluir aquisição?', `Deseja excluir a aquisição #${a.id}?`, 'Excluir', true))) return
  try {
    await api.delete(`/aquisicoes/${a.id}`)
    sucesso('Aquisição excluída')
    await carregar()
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}

watch([busca, tipo], carregar)
onMounted(carregar)
</script>
