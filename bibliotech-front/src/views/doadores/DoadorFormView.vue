<template>
  <div>
    <CabecalhoPagina :titulo="id ? 'Editar Doador' : 'Cadastrar Doador'" />
    <div class="card">
      <div class="card-body">
        <form @submit.prevent="salvar">
          <VinculoAluno v-model="usuarioId" @selecionado="preencherComAluno" />
          <PessoaCampos v-model="form" :contato-obrigatorio="false" />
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
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import PessoaCampos, { type PessoaForm } from '@/components/PessoaCampos.vue'
import VinculoAluno from '@/components/VinculoAluno.vue'
import { api } from '@/services/api'
import { erro, sucesso } from '@/utils/alertas'
import { documento, telefone } from '@/utils/formatos'
import type { Doador, Usuario } from '@/types'

const route = useRoute()
const router = useRouter()
const id = route.params.id as string | undefined
const form = ref<PessoaForm>({ tipoPessoa: 'PF', cpfCnpj: '', nome: '', telefone: '', email: '' })
const usuarioId = ref<number | null>(null)
const enviando = ref(false)

onMounted(async () => {
  if (!id) return
  try {
    const { data } = await api.get<Doador>(`/doadores/${id}`)
    form.value = {
      tipoPessoa: data.tipoPessoa,
      cpfCnpj: documento(data.cpfCnpj),
      nome: data.nome,
      telefone: telefone(data.telefone),
      email: data.email ?? '',
    }
    usuarioId.value = data.usuarioId
  } catch (e) {
    erro(e)
    router.push('/doadores')
  }
})

function preencherComAluno(aluno: Usuario | null) {
  if (!aluno) return
  form.value = { ...form.value, tipoPessoa: 'PF', nome: aluno.nome, telefone: telefone(aluno.telefone), email: aluno.email }
}

async function salvar() {
  enviando.value = true
  try {
    const corpo = { ...form.value, usuarioId: usuarioId.value }
    const { data } = id ? await api.put<Doador>(`/doadores/${id}`, corpo) : await api.post<Doador>('/doadores', corpo)
    sucesso(id ? 'Doador atualizado' : 'Doador cadastrado')
    const voltar = route.query.voltar as string | undefined
    router.push(voltar ? { path: voltar, query: { doadorId: data.id } } : '/doadores')
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  } finally {
    enviando.value = false
  }
}
</script>
