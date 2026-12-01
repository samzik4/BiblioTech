<template>
  <div v-if="livro">
    <CabecalhoPagina :titulo="livro.titulo" :subtitulo="livro.autor">
      <button class="btn btn-secondary" @click="router.push('/livros')"><i class="mdi mdi-arrow-left"></i> Voltar</button>
      <RouterLink :to="`/livros/${livro.id}/editar`" class="btn btn-primary"><i class="mdi mdi-pencil"></i> Editar Livro</RouterLink>
    </CabecalhoPagina>

    <div class="row">
      <div class="col-md-6 grid-margin stretch-card">
        <div class="card">
          <div class="card-body">
            <p class="mb-2"><span class="text-muted">ISBN:</span> {{ livro.isbn }}</p>
            <p class="mb-2"><span class="text-muted">Editora:</span> {{ livro.editora }}</p>
            <p class="mb-2"><span class="text-muted">Ano:</span> {{ livro.anoPublicacao }}</p>
            <p class="mb-0"><span class="text-muted">Gênero:</span> {{ livro.genero }}</p>
          </div>
        </div>
      </div>
      <div class="col-md-6 grid-margin stretch-card">
        <div class="card">
          <div class="card-body">
            <p class="mb-2"><span class="text-muted">Exemplares:</span> {{ livro.totalExemplares }}</p>
            <p class="mb-2"><span class="text-muted">Disponíveis:</span> <span class="text-success">{{ livro.disponiveis }}</span></p>
            <p class="mb-0 text-muted">Sinopse</p>
            <p class="mb-0">{{ livro.sinopse || '-' }}</p>
          </div>
        </div>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <h4 class="card-title mb-0">Exemplares relacionados</h4>
          <RouterLink :to="{ path: '/exemplares/novo', query: { livroId: livro.id } }" class="btn btn-sm btn-primary">
            <i class="mdi mdi-plus"></i> Cadastrar Exemplar
          </RouterLink>
        </div>
        <div v-if="exemplares.length" class="table-responsive">
          <table class="table">
            <thead>
              <tr>
                <th>Código</th>
                <th>Localização</th>
                <th>Situação</th>
                <th>Aquisição</th>
                <th class="text-right">Ações</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="e in exemplares" :key="e.id">
                <td>{{ e.codigo }}</td>
                <td>{{ e.localizacao }}</td>
                <td><SeloSituacao :valor="e.status" /></td>
                <td>
                  <RouterLink v-if="e.aquisicaoId" :to="`/aquisicoes/${e.aquisicaoId}`">{{ e.aquisicao }}</RouterLink>
                  <span v-else class="text-muted">-</span>
                </td>
                <td><BotoesAcao @ver="verHistorico(e)" @editar="editar(e)" @excluir="excluir(e)" /></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-else class="vazio">Nenhum exemplar cadastrado.</p>
      </div>
    </div>

    <ModalJanela :aberto="!!edicao" :titulo="`Editar Exemplar ${edicao?.codigo ?? ''}`" @fechar="edicao = null">
      <form v-if="edicao" id="form-exemplar" @submit.prevent="salvarExemplar">
        <div class="form-group">
          <label>Localização</label>
          <CampoSelect v-model="formExemplar.localizacaoId" :opcoes="localizacoes.map((l) => ({ valor: l.id, rotulo: `${l.setor} - Estante ${l.estante}, Prateleira ${l.prateleira}` }))" />
          <small class="text-muted">Mudar de estante/prateleira gera um novo código.</small>
        </div>
        <div class="form-group">
          <label>Situação</label>
          <CampoSelect v-model="formExemplar.statusId" :opcoes="statusManuais.map((s) => ({ valor: s.id, rotulo: s.nome }))" :disabled="edicao.statusId === 2" />
          <small v-if="edicao.statusId === 2" class="text-warning">Exemplar emprestado: registre a devolução para alterar a situação.</small>
        </div>
        <div v-if="formExemplar.statusId !== edicao.statusId" class="form-group">
          <label>Descrição (justificativa) <span class="obrigatorio">*</span></label>
          <textarea v-model="formExemplar.descricao" class="form-control" rows="3" maxlength="500" required></textarea>
        </div>
      </form>
      <template #rodape>
        <button class="btn btn-cancelar" @click="edicao = null">Cancelar</button>
        <button class="btn btn-primary" type="submit" form="form-exemplar">Salvar</button>
      </template>
    </ModalJanela>

    <ModalJanela :aberto="!!historicoDe" :titulo="`Histórico do exemplar ${historicoDe?.codigo ?? ''}`" tamanho="lg" @fechar="historicoDe = null">
      <table v-if="historico.length" class="table table-sm">
        <thead>
          <tr><th>Data</th><th>De</th><th>Para</th><th>Descrição</th><th>Funcionário</th></tr>
        </thead>
        <tbody>
          <tr v-for="h in historico" :key="h.id">
            <td>{{ dataHora(h.data) }}</td>
            <td>{{ h.statusAnterior ?? '-' }}</td>
            <td>{{ h.statusNovo }}</td>
            <td>{{ h.descricao ?? '-' }}</td>
            <td>{{ h.funcionario }}</td>
          </tr>
        </tbody>
      </table>
      <template #rodape>
        <button class="btn btn-secondary" @click="historicoDe = null"><i class="mdi mdi-arrow-left"></i> Voltar</button>
      </template>
    </ModalJanela>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import ModalJanela from '@/components/ModalJanela.vue'
import SeloSituacao from '@/components/SeloSituacao.vue'
import { api } from '@/services/api'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { dataHora } from '@/utils/formatos'
import type { Exemplar, Historico, Livro, Localizacao, Status } from '@/types'

const route = useRoute()
const router = useRouter()
const livro = ref<Livro | null>(null)
const exemplares = ref<Exemplar[]>([])
const localizacoes = ref<Localizacao[]>([])
const status = ref<Status[]>([])
const edicao = ref<Exemplar | null>(null)
const formExemplar = reactive({ localizacaoId: 0, statusId: 0, descricao: '' })
const historicoDe = ref<Exemplar | null>(null)
const historico = ref<Historico[]>([])

const statusManuais = computed(() => status.value.filter((s) => s.id !== 2 || edicao.value?.statusId === 2))

async function carregar() {
  try {
    const { data } = await api.get(`/livros/${route.params.id}/detalhe`)
    livro.value = data.livro
    exemplares.value = data.exemplares
  } catch (e) {
    erro(e)
    router.push('/livros')
  }
}

onMounted(async () => {
  await carregar()
  const [l, s] = await Promise.all([api.get<Localizacao[]>('/localizacoes'), api.get<Status[]>('/exemplares/status')])
  localizacoes.value = l.data
  status.value = s.data
})

function editar(e: Exemplar) {
  edicao.value = e
  Object.assign(formExemplar, { localizacaoId: e.localizacaoId, statusId: e.statusId, descricao: '' })
}

async function salvarExemplar() {
  if (!edicao.value) return
  try {
    await api.put(`/exemplares/${edicao.value.id}`, formExemplar)
    sucesso('Exemplar atualizado')
    edicao.value = null
    await carregar()
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  }
}

async function verHistorico(e: Exemplar) {
  historicoDe.value = e
  historico.value = []
  try {
    historico.value = (await api.get<Historico[]>(`/exemplares/${e.id}/historico`)).data
  } catch (err) {
    erro(err)
  }
}

async function excluir(e: Exemplar) {
  if (!(await confirmar('Excluir exemplar?', `Deseja excluir o exemplar ${e.codigo}?`, 'Excluir', true))) return
  try {
    await api.delete(`/exemplares/${e.id}`)
    sucesso('Exemplar excluído')
    await carregar()
  } catch (err) {
    erro(err, 'Não foi possível excluir')
  }
}
</script>
