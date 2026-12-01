<template>
  <div>
    <CabecalhoPagina titulo="Gêneros" subtitulo="Classificação dos livros do acervo">
      <button class="btn btn-primary" @click="abrir()"><i class="mdi mdi-plus"></i> Cadastrar Gênero</button>
    </CabecalhoPagina>
    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por nome" />
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Nome</th><th class="col-num">Livros</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="g in visiveis" :key="g.id">
                <td>{{ g.nome }}</td>
                <td class="col-num">
                  <RouterLink v-if="g.totalLivros" :to="{ path: '/livros', query: { generoId: g.id } }">{{ g.totalLivros }}</RouterLink>
                  <span v-else class="text-muted">0</span>
                </td>
                <td class="col-acoes"><BotoesAcao :ver="false" @editar="abrir(g)" @excluir="excluir(g)" /></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">{{ busca ? 'Nenhum gênero encontrado.' : 'Nenhum gênero cadastrado.' }}</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>

    <ModalJanela :aberto="aberto" :titulo="form.id ? 'Editar Gênero' : 'Cadastrar Gênero'" tamanho="sm" @fechar="aberto = false">
      <form id="form-genero" @submit.prevent="salvar">
        <div class="form-group mb-0">
          <label>Nome <span class="obrigatorio">*</span></label>
          <input v-model="form.nome" class="form-control" maxlength="60" required />
        </div>
      </form>
      <template #rodape>
        <button class="btn btn-cancelar" @click="aberto = false">Cancelar</button>
        <button class="btn btn-primary" type="submit" form="form-genero">Salvar</button>
      </template>
    </ModalJanela>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import ModalJanela from '@/components/ModalJanela.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import { api } from '@/services/api'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { usePaginacao } from '@/utils/paginacao'
import type { Genero } from '@/types'

const generos = ref<Genero[]>([])
const carregando = ref(true)
const aberto = ref(false)
const form = reactive({ id: 0, nome: '' })
const busca = ref('')
const filtrados = computed(() => {
  const t = busca.value.toLowerCase()
  return t ? generos.value.filter((g) => g.nome.toLowerCase().includes(t)) : generos.value
})
const { pagina, totalPaginas, visiveis } = usePaginacao(filtrados)

async function carregar() {
  try {
    generos.value = (await api.get<Genero[]>('/generos')).data
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
}

function abrir(g?: Genero) {
  Object.assign(form, { id: g?.id ?? 0, nome: g?.nome ?? '' })
  aberto.value = true
}

async function salvar() {
  try {
    if (form.id) await api.put(`/generos/${form.id}`, form)
    else await api.post('/generos', form)
    sucesso(form.id ? 'Gênero atualizado' : 'Gênero cadastrado')
    aberto.value = false
    await carregar()
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  }
}

async function excluir(g: Genero) {
  if (!(await confirmar('Excluir gênero?', `Deseja excluir "${g.nome}"?`, 'Excluir', true))) return
  try {
    await api.delete(`/generos/${g.id}`)
    sucesso('Gênero excluído')
    await carregar()
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}

onMounted(carregar)
</script>
