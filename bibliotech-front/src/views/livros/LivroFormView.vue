<template>
  <div>
    <CabecalhoPagina :titulo="id ? 'Editar Livro' : 'Cadastrar Livro'" />
    <div class="card">
      <div class="card-body">
        <form @submit.prevent="salvar">
          <div class="row">
            <div class="form-group col-md-8">
              <label>Título <span class="obrigatorio">*</span></label>
              <input v-model="form.titulo" class="form-control" maxlength="255" required />
            </div>
            <div class="form-group col-md-4">
              <label>ISBN <span class="obrigatorio">*</span></label>
              <input v-model="form.isbn" class="form-control" maxlength="17" required />
            </div>
            <div class="form-group col-md-6">
              <label>Autor <span class="obrigatorio">*</span></label>
              <input v-model="form.autor" class="form-control" maxlength="150" required />
            </div>
            <div class="form-group col-md-6">
              <label>Editora <span class="obrigatorio">*</span></label>
              <input v-model="form.editora" class="form-control" maxlength="100" required />
            </div>
            <div class="form-group col-md-4">
              <label>Ano de publicação <span class="obrigatorio">*</span></label>
              <input v-model.number="form.anoPublicacao" type="number" class="form-control" min="1000" :max="anoAtual" required />
            </div>
            <div class="form-group col-md-8">
              <label>Gênero <span class="obrigatorio">*</span></label>
              <CampoSelect v-model="form.generoId" :opcoes="generos.map((g) => ({ valor: g.id, rotulo: g.nome }))" required />
            </div>
            <div class="form-group col-12">
              <label>Sinopse</label>
              <textarea v-model="form.sinopse" class="form-control" rows="4" maxlength="2000"></textarea>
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
import type { Genero, Livro } from '@/types'

const route = useRoute()
const router = useRouter()
const id = route.params.id as string | undefined
const anoAtual = new Date().getFullYear()
const generos = ref<Genero[]>([])
const enviando = ref(false)
const form = reactive({
  titulo: '',
  autor: '',
  editora: '',
  sinopse: '',
  anoPublicacao: null as number | null,
  isbn: '',
  generoId: '' as number | '',
})

onMounted(async () => {
  try {
    generos.value = (await api.get<Genero[]>('/generos')).data
    if (id) {
      const { data } = await api.get<Livro>(`/livros/${id}`)
      Object.assign(form, { ...data, sinopse: data.sinopse ?? '' })
    }
  } catch (e) {
    erro(e)
    router.push('/livros')
  }
})

async function salvar() {
  enviando.value = true
  try {
    if (id) {
      await api.put(`/livros/${id}`, form)
      sucesso('Livro atualizado')
      router.push(`/livros/${id}`)
    } else {
      const { data } = await api.post<Livro>('/livros', form)
      sucesso('Livro cadastrado')
      const cadastrar = await proximoPasso('Livro cadastrado!', `Deseja cadastrar um exemplar de "${nomeCurto(form.titulo)}"?`)
      router.push(cadastrar ? { path: '/exemplares/novo', query: { livroId: data.id } } : '/livros')
    }
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  } finally {
    enviando.value = false
  }
}
</script>
