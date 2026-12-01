<template>
  <ModalJanela :aberto="aberto" titulo="Gerar Relatórios" tamanho="xl" @fechar="fechar">
    <div class="nao-imprimir">
      <div class="row">
        <div class="form-group col-md-3">
          <label>Relatório</label>
          <CampoSelect
            v-model="filtros.tipo"
            :opcoes="[
              { valor: 'emprestimos', rotulo: 'Empréstimos' },
              { valor: 'livros', rotulo: 'Livros' },
              { valor: 'usuarios', rotulo: 'Alunos' },
              { valor: 'aquisicoes', rotulo: 'Aquisições' },
            ]"
          />
        </div>
        <div class="form-group col-md-3">
          <label>Data inicial</label>
          <input v-model="filtros.inicio" type="date" class="form-control" />
        </div>
        <div class="form-group col-md-3">
          <label>Data final</label>
          <input v-model="filtros.fim" type="date" class="form-control" />
        </div>
        <div v-if="filtros.tipo === 'emprestimos'" class="form-group col-md-3">
          <label>Situação</label>
          <CampoSelect
            v-model="filtros.situacao"
            :opcoes="[
              { valor: '', rotulo: 'Todas' },
              { valor: 'Ativo', rotulo: 'Em dia' },
              { valor: 'Vencido', rotulo: 'Vencido' },
              { valor: 'Devolvido', rotulo: 'Devolvido' },
            ]"
          />
        </div>
        <div v-if="filtros.tipo === 'aquisicoes'" class="form-group col-md-3">
          <label>Tipo de aquisição</label>
          <CampoSelect
            v-model="filtros.tipoAquisicao"
            :opcoes="[
              { valor: '', rotulo: 'Todos' },
              { valor: 'Compra', rotulo: 'Compra' },
              { valor: 'Doacao', rotulo: 'Doação' },
            ]"
          />
        </div>
        <div v-if="filtros.tipo === 'livros'" class="form-group col-md-3">
          <label>Gênero</label>
          <CampoSelect v-model="filtros.generoId" :opcoes="[{ valor: '' as const, rotulo: 'Todos' }, ...generos.map((g) => ({ valor: g.id, rotulo: g.nome }))]" />
        </div>
      </div>
      <p class="text-muted small mb-0">
        Em Livros e Usuários, o período filtra os empréstimos contabilizados. Em Empréstimos e Aquisições, filtra a data do registro.
      </p>
    </div>

    <div v-if="relatorio" class="mt-4">
      <h4>{{ relatorio.titulo }}</h4>
      <div v-if="relatorio.linhas.length" class="table-responsive">
        <table class="table table-sm">
          <thead>
            <tr>
              <th v-for="c in relatorio.colunas" :key="c">{{ c }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(linha, i) in relatorio.linhas" :key="i">
              <td v-for="(celula, j) in linha" :key="j">{{ celula }}</td>
            </tr>
          </tbody>
        </table>
        <p class="text-muted mt-2">Total de registros: {{ relatorio.linhas.length }}</p>
      </div>
    </div>

    <template #rodape>
      <div class="nao-imprimir d-flex botoes">
        <button class="btn btn-cancelar" @click="fechar">Cancelar</button>
        <button v-if="relatorio?.linhas.length" class="btn btn-info" @click="imprimir">
          <i class="mdi mdi-printer"></i> Imprimir
        </button>
        <button class="btn btn-primary" :disabled="carregando" @click="gerar">Gerar Relatório</button>
      </div>
    </template>
  </ModalJanela>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { reactive, ref, watch } from 'vue'
import ModalJanela from './ModalJanela.vue'
import { api } from '@/services/api'
import { aviso, erro } from '@/utils/alertas'
import type { Genero, Relatorio } from '@/types'

const props = defineProps<{ aberto: boolean }>()
const emit = defineEmits<{ fechar: [] }>()

const filtros = reactive({ tipo: 'emprestimos', inicio: '', fim: '', situacao: '', tipoAquisicao: '', generoId: '' as number | '' })
const relatorio = ref<Relatorio | null>(null)
const generos = ref<Genero[]>([])
const carregando = ref(false)

watch(
  () => props.aberto,
  async (aberto) => {
    if (aberto && !generos.value.length) generos.value = (await api.get('/generos')).data
  },
)
watch(() => filtros.tipo, () => (relatorio.value = null))

async function gerar() {
  carregando.value = true
  try {
    const params = Object.fromEntries(Object.entries(filtros).filter(([k, v]) => k !== 'tipo' && v !== ''))
    const { data } = await api.get<Relatorio>(`/relatorios/${filtros.tipo}`, { params })
    relatorio.value = data
    if (!data.linhas.length) aviso('Nenhum dado encontrado', 'Não existem registros para os filtros selecionados.')
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
}

function imprimir() {
  window.print()
}

function fechar() {
  relatorio.value = null
  emit('fechar')
}
</script>

<style scoped>
.botoes {
  gap: 8px;
}
</style>
