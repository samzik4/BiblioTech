<template>
  <div>
    <CabecalhoPagina titulo="Consultar Empréstimos" subtitulo="Empréstimos registrados na biblioteca">
      <RouterLink to="/devolucao" class="btn btn-secondary"><i class="mdi mdi-keyboard-return"></i> Devolução</RouterLink>
      <RouterLink to="/emprestimos/novo" class="btn btn-primary"><i class="mdi mdi-plus"></i> Registrar Empréstimo</RouterLink>
    </CabecalhoPagina>
    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por matrícula, nome, livro ou exemplar">
          <CampoSelect
            v-model="situacao"
            :opcoes="[
              { valor: '', rotulo: 'Todas as situações' },
              { valor: 'Abertos', rotulo: 'Em aberto (todos)' },
              { valor: 'Ativo', rotulo: 'Em dia' },
              { valor: 'Vencido', rotulo: 'Vencido' },
              { valor: 'Devolvido', rotulo: 'Devolvido' },
            ]"
          />
        </FiltroBusca>
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Aluno</th><th>Matrícula</th><th>Livro</th><th>Exemplar</th><th class="col-num">Empréstimo</th><th class="col-num">Prevista</th><th class="col-num">Situação</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="e in visiveis" :key="e.id">
                <td>{{ e.usuario }}</td>
                <td>{{ e.matricula }}</td>
                <td>{{ e.livro }}</td>
                <td>{{ e.codigoExemplar }}</td>
                <td class="col-num">{{ data(e.dataEmprestimo) }}</td>
                <td class="col-num">{{ data(e.dataPrevista) }}</td>
                <td class="col-num"><SeloSituacao :valor="e.situacao" /></td>
                <td class="col-acoes">
                  <div class="acoes">
                    <button class="btn-acao info" title="Detalhes" @click="selecionado = e"><i class="mdi mdi-eye-outline"></i></button>
                    <button v-if="e.situacao !== 'Devolvido'" class="btn-acao aviso" title="Devolver" @click="devolver = e">
                      <i class="mdi mdi-keyboard-return"></i>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !emprestimos.length" class="vazio">Nenhum empréstimo encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>

    <ModalJanela :aberto="!!selecionado" :titulo="`Empréstimo #${selecionado?.id ?? ''}`" tamanho="lg" @fechar="selecionado = null">
      <div v-if="selecionado" class="row">
        <div class="col-md-6"><p class="text-muted mb-1">Usuário</p><p>{{ selecionado.usuario }} ({{ selecionado.matricula }})</p></div>
        <div class="col-md-6"><p class="text-muted mb-1">Situação</p><p><SeloSituacao :valor="selecionado.situacao" /></p></div>
        <div class="col-md-6"><p class="text-muted mb-1">Livro</p><p>{{ selecionado.livro }}</p></div>
        <div class="col-md-6"><p class="text-muted mb-1">Exemplar</p><p>{{ selecionado.codigoExemplar }}</p></div>
        <div class="col-md-4"><p class="text-muted mb-1">Data do empréstimo</p><p>{{ data(selecionado.dataEmprestimo) }}</p></div>
        <div class="col-md-4"><p class="text-muted mb-1">Devolução prevista</p><p>{{ data(selecionado.dataPrevista) }}</p></div>
        <div class="col-md-4"><p class="text-muted mb-1">Devolvido em</p><p>{{ data(selecionado.dataDevolucao) }}</p></div>
        <div class="col-12"><p class="text-muted mb-1">Registrado por</p><p>{{ selecionado.funcionario }}</p></div>
        <div v-if="selecionado.diasAtraso" class="col-12">
          <div class="alert alert-danger mb-0">
            {{ selecionado.diasAtraso }} dia(s) de atraso.
            <template v-if="selecionado.penalidade">
              Penalidade de {{ selecionado.penalidade.diasPenalidade }} dia(s): {{ data(selecionado.penalidade.dataInicio) }} a {{ data(selecionado.penalidade.dataFim) }}.
            </template>
          </div>
        </div>
      </div>
      <template #rodape>
        <button class="btn btn-secondary" @click="selecionado = null"><i class="mdi mdi-arrow-left"></i> Voltar</button>
      </template>
    </ModalJanela>

    <DevolucaoModal :emprestimo="devolver" @fechar="devolver = null" @devolvido="aposDevolver" />
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import DevolucaoModal from '@/components/DevolucaoModal.vue'
import ModalJanela from '@/components/ModalJanela.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import SeloSituacao from '@/components/SeloSituacao.vue'
import { api } from '@/services/api'
import { erro } from '@/utils/alertas'
import { data } from '@/utils/formatos'
import { usePaginacao } from '@/utils/paginacao'
import type { Emprestimo } from '@/types'

const route = useRoute()
const emprestimos = ref<Emprestimo[]>([])
const busca = ref('')
const situacao = ref((route.query.situacao as string) ?? '')
const carregando = ref(true)
const selecionado = ref<Emprestimo | null>(null)
const devolver = ref<Emprestimo | null>(null)
const { pagina, totalPaginas, visiveis } = usePaginacao(emprestimos)

async function carregar() {
  try {
    emprestimos.value = (
      await api.get<Emprestimo[]>('/emprestimos', { params: { situacao: situacao.value || undefined, busca: busca.value || undefined } })
    ).data
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
}

async function aposDevolver() {
  devolver.value = null
  await carregar()
}

watch([busca, situacao], carregar)
onMounted(carregar)
</script>
