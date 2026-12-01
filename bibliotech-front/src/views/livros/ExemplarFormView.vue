<template>
  <div>
    <CabecalhoPagina titulo="Cadastrar Exemplar" subtitulo="O código é gerado automaticamente pela estante, prateleira e sequência" />
    <div class="card">
      <div class="card-body">
        <form @submit.prevent="salvar">
          <div class="row">
            <div class="form-group col-md-6">
              <label>Livro <span class="obrigatorio">*</span></label>
              <CampoSelect
                v-model="form.livroId"
                :opcoes="livros.map((l) => ({ valor: l.id, rotulo: l.titulo, detalhe: `${l.autor} · ISBN ${l.isbn}` }))"
                required
                @change="carregarPendentes"
              />
            </div>
            <div class="form-group col-md-6">
              <label>Localização <span class="obrigatorio">*</span></label>
              <CampoSelect v-model="form.localizacaoId" :opcoes="localizacoes.map((l) => ({ valor: l.id, rotulo: `${l.setor} - Estante ${l.estante}, Prateleira ${l.prateleira}` }))" required />
              <small class="text-muted">
                Não encontrou? <RouterLink to="/localizacoes">Cadastre a localização</RouterLink>.
              </small>
            </div>
            <div class="form-group col-md-6">
              <label>Aquisição relacionada</label>
              <CampoSelect
                v-model="form.itemAquisicaoId"
                :opcoes="[{ valor: null, rotulo: 'Nenhuma' }, ...pendentes.map((p) => ({ valor: p.itemId, rotulo: p.descricao, detalhe: `Restam ${p.restantes}` }))]"
                :placeholder="pendentes.length ? 'Nenhuma' : 'Nenhuma aquisição pendente para este livro'"
                :disabled="!pendentes.length"
              />
            </div>
            <div class="form-group col-md-6">
              <label>Situação inicial</label>
              <input class="form-control" value="Disponível" readonly />
            </div>
          </div>
          <div class="d-flex justify-content-end botoes">
            <button type="button" class="btn btn-cancelar" @click="router.back()">Cancelar</button>
            <button type="submit" class="btn btn-primary" :disabled="enviando">Salvar</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import { api } from '@/services/api'
import { nomeCurto, proximoPasso, erro, sucesso } from '@/utils/alertas'
import type { Exemplar, Livro, Localizacao } from '@/types'

interface Pendente {
  itemId: number
  aquisicaoId: number
  descricao: string
  restantes: number
}

const route = useRoute()
const router = useRouter()
const livros = ref<Livro[]>([])
const localizacoes = ref<Localizacao[]>([])
const pendentes = ref<Pendente[]>([])
const enviando = ref(false)
const form = reactive({
  livroId: (route.query.livroId ? Number(route.query.livroId) : '') as number | '',
  localizacaoId: '' as number | '',
  itemAquisicaoId: null as number | null,
})

async function carregarPendentes() {
  form.itemAquisicaoId = null
  pendentes.value = form.livroId ? (await api.get('/aquisicoes/itens-pendentes', { params: { livroId: form.livroId } })).data : []
}

onMounted(async () => {
  try {
    const [l, loc] = await Promise.all([api.get<Livro[]>('/livros'), api.get<Localizacao[]>('/localizacoes')])
    livros.value = l.data
    localizacoes.value = loc.data
    await carregarPendentes()
  } catch (e) {
    erro(e)
  }
})

async function salvar() {
  enviando.value = true
  try {
    const { data } = await api.post<Exemplar>('/exemplares', form)
    sucesso(`Exemplar ${data.codigo} cadastrado`)
    const titulo = livros.value.find((l) => l.id === data.livroId)?.titulo ?? 'este livro'
    if (await proximoPasso('Exemplar cadastrado!', `Deseja cadastrar outro exemplar de "${nomeCurto(titulo)}"?`)) {
      await carregarPendentes()
    } else {
      router.push('/livros')
    }
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  } finally {
    enviando.value = false
  }
}
</script>
