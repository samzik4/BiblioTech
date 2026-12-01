<template>
  <div>
    <CabecalhoPagina :titulo="`${saudacao}, ${primeiroNome}!`" subtitulo="Visão geral da biblioteca">
      <RouterLink to="/emprestimos/novo" class="btn btn-primary"><i class="mdi mdi-plus"></i> Registrar Empréstimo</RouterLink>
    </CabecalhoPagina>

    <div class="row">
      <div v-for="c in cards" :key="c.titulo" class="col-xl col-sm-6 grid-margin stretch-card">
        <RouterLink :to="c.rota" class="card card-indicador text-decoration-none">
          <div class="card-body">
            <h6 class="text-muted font-weight-normal">{{ c.titulo }}</h6>
            <div class="valor" :class="c.cor">{{ painel ? c.valor() : '…' }}</div>
          </div>
        </RouterLink>
      </div>
    </div>

    <div class="row">
      <div class="col-lg-8 grid-margin stretch-card">
        <div class="card">
          <div class="card-body">
            <h4 class="card-title">5 gêneros com mais empréstimos</h4>
            <GraficoGeneros v-if="painel?.generos.length" :dados="painel.generos" />
            <p v-else class="vazio">Ainda não há empréstimos registrados.</p>
          </div>
        </div>
      </div>
      <div class="col-lg-4 grid-margin stretch-card">
        <div class="card">
          <div class="card-body d-flex flex-column align-items-center justify-content-center">
            <h4 class="card-title">Gerar Relatórios</h4>
            <button class="btn btn-outline-light btn-rounded btn-icon botao-relatorio mt-3" title="Relatórios" @click="relatorios = true">
              <i class="mdi mdi-printer"></i>
            </button>
            <p class="text-muted mt-3 mb-0 text-center">Livros, usuários, aquisições e empréstimos por período.</p>
          </div>
        </div>
      </div>
    </div>

    <div class="row">
      <div class="col-12 grid-margin">
        <div class="card">
          <div class="card-body">
            <div class="d-flex justify-content-between align-items-center">
              <h4 class="card-title mb-0">Empréstimos vencidos</h4>
              <RouterLink to="/emprestimos?situacao=Vencido" class="btn btn-sm btn-outline-danger">Ver todos</RouterLink>
            </div>
            <div v-if="painel?.ultimosAtrasados.length" class="table-responsive mt-3">
              <table class="table">
                <thead>
                  <tr>
                    <th>Usuário</th>
                    <th>Matrícula</th>
                    <th>Livro</th>
                    <th>Exemplar</th>
                    <th>Prevista</th>
                    <th>Atraso</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="e in painel.ultimosAtrasados" :key="e.id">
                    <td>{{ e.usuario }}</td>
                    <td>{{ e.matricula }}</td>
                    <td>{{ e.livro }}</td>
                    <td>{{ e.codigoExemplar }}</td>
                    <td>{{ data(e.dataPrevista) }}</td>
                    <td class="text-danger">{{ e.diasAtraso }} dia(s)</td>
                  </tr>
                </tbody>
              </table>
            </div>
            <p v-else class="vazio">Nenhum empréstimo vencido.</p>
          </div>
        </div>
      </div>
    </div>

    <RelatoriosModal :aberto="relatorios" @fechar="relatorios = false" />
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import GraficoGeneros from '@/components/GraficoGeneros.vue'
import RelatoriosModal from '@/components/RelatoriosModal.vue'
import { api } from '@/services/api'
import { sessao } from '@/services/sessao'
import { erro } from '@/utils/alertas'
import { data } from '@/utils/formatos'
import type { Dashboard } from '@/types'

const painel = ref<Dashboard | null>(null)
const relatorios = ref(false)

const hora = new Date().getHours()
const saudacao = hora < 12 ? 'Bom dia' : hora < 18 ? 'Boa tarde' : 'Boa noite'
const primeiroNome = computed(() => sessao.funcionario?.nome.split(' ')[0] ?? '')

const cards = [
  { titulo: 'Alunos cadastrados', cor: 'text-success', rota: '/usuarios', valor: () => painel.value!.usuarios },
  { titulo: 'Livros / Exemplares', cor: 'text-info', rota: '/livros', valor: () => `${painel.value!.livros} / ${painel.value!.exemplares}` },
  { titulo: 'Empréstimos abertos', cor: 'text-warning', rota: '/emprestimos?situacao=Abertos', valor: () => painel.value!.emprestimosAbertos },
  { titulo: 'Atrasados', cor: 'text-danger', rota: '/emprestimos?situacao=Vencido', valor: () => painel.value!.atrasados },
]

onMounted(async () => {
  try {
    painel.value = (await api.get<Dashboard>('/dashboard')).data
  } catch (e) {
    erro(e, 'Erro ao carregar o painel')
  }
})
</script>

<style scoped>
.botao-relatorio {
  width: 96px;
  height: 96px;
  font-size: 2.5rem;
}
</style>
