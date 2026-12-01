<template>
  <div>
    <CabecalhoPagina :titulo="id ? 'Editar Aluno' : 'Cadastrar Aluno'" />
    <div class="card">
      <div class="card-body">
        <form @submit.prevent="salvar">
          <div class="row">
            <div class="form-group col-md-6">
              <label>Nome <span class="obrigatorio">*</span></label>
              <input v-model="form.nome" class="form-control" maxlength="100" required />
            </div>
            <div class="form-group col-md-6">
              <label>E-mail <span class="obrigatorio">*</span></label>
              <input v-model="form.email" type="email" class="form-control" maxlength="150" required />
            </div>
            <div class="form-group col-md-6">
              <label>Matrícula <span class="obrigatorio">*</span></label>
              <input v-model="form.matricula" class="form-control" maxlength="30" required />
            </div>
            <div class="form-group col-md-6">
              <label>Telefone <span class="obrigatorio">*</span></label>
              <input v-model="form.telefone" v-mascara="'telefone'" class="form-control" placeholder="(69) 99999-9999" required />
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
import { onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import { api } from '@/services/api'
import { erro, sucesso } from '@/utils/alertas'
import { telefone } from '@/utils/formatos'

const route = useRoute()
const router = useRouter()
const id = route.params.id as string | undefined
const form = reactive({ nome: '', email: '', matricula: '', telefone: '' })
const enviando = ref(false)

onMounted(async () => {
  if (!id) return
  try {
    const { data } = await api.get(`/usuarios/${id}`)
    Object.assign(form, { nome: data.nome, email: data.email, matricula: data.matricula, telefone: telefone(data.telefone) })
  } catch (e) {
    erro(e)
    router.push('/usuarios')
  }
})

async function salvar() {
  enviando.value = true
  try {
    if (id) await api.put(`/usuarios/${id}`, form)
    else await api.post('/usuarios', form)
    sucesso(id ? 'Aluno atualizado' : 'Aluno cadastrado')
    router.push('/usuarios')
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  } finally {
    enviando.value = false
  }
}
</script>

