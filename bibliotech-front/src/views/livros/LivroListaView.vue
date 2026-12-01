<template>
  <div>
    <CabecalhoPagina titulo="Consultar Acervo" subtitulo="Livros cadastrados e disponibilidade">
      <RouterLink to="/exemplares/novo" class="btn btn-secondary"><i class="mdi mdi-plus"></i> Cadastrar Exemplar</RouterLink>
      <RouterLink to="/livros/novo" class="btn btn-primary"><i class="mdi mdi-plus"></i> Cadastrar Livro</RouterLink>
    </CabecalhoPagina>

    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por título, autor ou ISBN">
          <CampoSelect v-model="generoId" :opcoes="[{ valor: '' as const, rotulo: 'Todos os gêneros' }, ...generos.map((g) => ({ valor: g.id, rotulo: g.nome }))]" />
        </FiltroBusca>
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr>
                <th>Título</th>
                <th>Autor</th>
                <th>Gênero</th>
                <th>ISBN</th>
                <th class="col-num">Disponibilidade</th>
                <th class="col-acoes text-right">Ações</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="l in visiveis" :key="l.id">
                <td>{{ l.titulo }}</td>
                <td>{{ l.autor }}</td>
                <td>{{ l.genero }}</td>
                <td>{{ l.isbn }}</td>
                <td class="col-num">
                  <span :class="l.disponiveis ? 'text-success' : 'text-danger'">{{ l.disponiveis }} de {{ l.totalExemplares }}</span>
                </td>
                <td class="col-acoes">
                  <BotoesAcao gerenciar @ver="router.push(`/livros/${l.id}`)" @editar="router.push(`/livros/${l.id}/editar`)" @excluir="excluir(l)" />
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">Nenhum livro encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import { api } from '@/services/api'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { usePaginacao } from '@/utils/paginacao'
import type { Genero, Livro } from '@/types'

const route = useRoute()
const router = useRouter()
const livros = ref<Livro[]>([])
const generos = ref<Genero[]>([])
const busca = ref((route.query.busca as string) ?? '')
const generoId = ref<number | ''>(route.query.generoId ? Number(route.query.generoId) : '')
const carregando = ref(true)

const filtrados = computed(() => {
  const t = busca.value.trim().toLowerCase()
  return livros.value.filter(
    (l) =>
      (!t || [l.titulo, l.autor, l.isbn].some((c) => c.toLowerCase().includes(t))) &&
      (generoId.value === '' || l.generoId === generoId.value),
  )
})
const { pagina, totalPaginas, visiveis } = usePaginacao(filtrados)

onMounted(async () => {
  try {
    const [l, g] = await Promise.all([api.get<Livro[]>('/livros'), api.get<Genero[]>('/generos')])
    livros.value = l.data
    generos.value = g.data
  } catch (e) {
    erro(e, 'Erro ao carregar o acervo')
  } finally {
    carregando.value = false
  }
})

async function excluir(l: Livro) {
  if (!(await confirmar('Excluir livro?', `Deseja excluir "${l.titulo}"?`, 'Excluir', true))) return
  try {
    await api.delete(`/livros/${l.id}`)
    livros.value = livros.value.filter((x) => x.id !== l.id)
    sucesso('Livro excluído')
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}
</script>
