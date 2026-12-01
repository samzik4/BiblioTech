<template>
  <div>
    <CabecalhoPagina :titulo="id ? 'Editar Fornecedor' : 'Cadastrar Fornecedor'" />
    <div class="card">
      <div class="card-body">
        <form @submit.prevent="salvar">
          <PessoaCampos v-model="form" contato-obrigatorio />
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
import { api } from '@/services/api'
import { erro, sucesso } from '@/utils/alertas'
import { documento, telefone } from '@/utils/formatos'
import type { Fornecedor } from '@/types'

const route = useRoute()
const router = useRouter()
const id = route.params.id as string | undefined
const form = ref<PessoaForm>({ tipoPessoa: 'PJ', cpfCnpj: '', nome: '', telefone: '', email: '' })
const enviando = ref(false)

onMounted(async () => {
  if (!id) return
  try {
    const { data } = await api.get<Fornecedor>(`/fornecedores/${id}`)
    form.value = { tipoPessoa: data.tipoPessoa, cpfCnpj: documento(data.cpfCnpj), nome: data.nome, telefone: telefone(data.telefone), email: data.email }
  } catch (e) {
    erro(e)
    router.push('/fornecedores')
  }
})

async function salvar() {
  enviando.value = true
  try {
    if (id) await api.put(`/fornecedores/${id}`, form.value)
    else await api.post('/fornecedores', form.value)
    sucesso(id ? 'Fornecedor atualizado' : 'Fornecedor cadastrado')
    router.push((route.query.voltar as string) || '/fornecedores')
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  } finally {
    enviando.value = false
  }
}
</script>
