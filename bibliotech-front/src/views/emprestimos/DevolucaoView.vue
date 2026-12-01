<template>
  <div>
    <CabecalhoPagina titulo="Registrar Devolução" subtitulo="Empréstimos em aberto, do mais recente para o mais antigo" />
    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por matrícula, nome, livro ou exemplar" />
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Aluno</th><th>Matrícula</th><th>Livro</th><th>Exemplar</th><th class="col-num">Prevista</th><th class="col-num">Situação</th><th class="text-right">Ação</th></tr>
            </thead>
            <tbody>
              <tr v-for="e in visiveis" :key="e.id">
                <td>{{ e.usuario }}</td>
                <td>{{ e.matricula }}</td>
                <td>{{ e.livro }}</td>
                <td>{{ e.codigoExemplar }}</td>
                <td class="col-num">{{ data(e.dataPrevista) }}</td>
                <td class="col-num">
                  <SeloSituacao :valor="e.situacao" />
                  <small v-if="e.diasAtraso" class="text-danger d-block">{{ e.diasAtraso }} dia(s)</small>
                </td>
                <td class="text-right"><button class="btn btn-outline-warning btn-sm btn-devolver" @click="selecionado = e"><i class="mdi mdi-keyboard-return"></i> Devolver</button></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !emprestimos.length" class="vazio">Nenhum empréstimo em aberto encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>
    <DevolucaoModal :emprestimo="selecionado" @fechar="selecionado = null" @devolvido="aposDevolver" />
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import DevolucaoModal from '@/components/DevolucaoModal.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import SeloSituacao from '@/components/SeloSituacao.vue'
import { api } from '@/services/api'
import { erro } from '@/utils/alertas'
import { data } from '@/utils/formatos'
import { usePaginacao } from '@/utils/paginacao'
import type { Emprestimo } from '@/types'

const emprestimos = ref<Emprestimo[]>([])
const busca = ref('')
const carregando = ref(true)
const selecionado = ref<Emprestimo | null>(null)
const { pagina, totalPaginas, visiveis } = usePaginacao(emprestimos)

async function carregar() {
  try {
    emprestimos.value = (await api.get<Emprestimo[]>('/emprestimos', { params: { situacao: 'Abertos', busca: busca.value || undefined } })).data
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
}

async function aposDevolver() {
  selecionado.value = null
  await carregar()
}

watch(busca, carregar)
onMounted(carregar)
</script>
