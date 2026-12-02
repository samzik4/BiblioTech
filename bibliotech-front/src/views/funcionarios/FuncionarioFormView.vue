<template>
  <div>
    <CabecalhoPagina :titulo="id ? 'Editar Funcionário' : 'Cadastrar Funcionário'" subtitulo="Depois de salvar, gere o link para o funcionário definir a própria senha" />
    <div class="card">
      <div class="card-body">
        <form @submit.prevent="salvar">
          <div class="row">
            <div class="form-group col-md-6">
              <label>Nome <span class="obrigatorio">*</span></label>
              <input v-model="form.nome" class="form-control" maxlength="100" required />
            </div>
            <div class="form-group col-md-3">
              <label>CPF <span class="obrigatorio">*</span></label>
              <input v-model="form.cpf" v-mascara="'cpf'" class="form-control" placeholder="000.000.000-00" required />
            </div>
            <div class="form-group col-md-3">
              <label>Data de admissão <span class="obrigatorio">*</span></label>
              <input v-model="form.dataAdmissao" type="date" class="form-control" :max="hoje()" required />
            </div>
            <div class="form-group col-md-6">
              <label>Telefone <span class="obrigatorio">*</span></label>
              <input v-model="form.telefone" v-mascara="'telefone'" class="form-control" placeholder="(69) 99999-9999" required />
            </div>
            <div class="form-group col-md-6">
              <label>E-mail (login) <span class="obrigatorio">*</span></label>
              <input v-model="form.email" type="email" class="form-control" maxlength="150" autocomplete="off" required />
            </div>
          </div>
          <div class="d-flex justify-content-end botoes">
            <button type="button" class="btn btn-cancelar" @click="router.back()">Cancelar</button>
            <button type="submit" class="btn btn-primary" :disabled="enviando">Salvar</button>
          </div>
        </form>
      </div>
    </div>

    <LinkSenhaModal :link="link?.link ?? null" :expira="link?.expira ?? null" :nome="form.nome" :email="form.email" @fechar="concluir" />
  </div>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import LinkSenhaModal from '@/components/LinkSenhaModal.vue'
import { api } from '@/services/api'
import { erro, sucesso } from '@/utils/alertas'
import { cpf, hoje, telefone } from '@/utils/formatos'
import { gerarLinkSenha, type LinkSenha } from '@/utils/linkSenha'
import type { Funcionario } from '@/types'

const route = useRoute()
const router = useRouter()
const id = route.params.id as string | undefined
const form = reactive({ nome: '', cpf: '', dataAdmissao: hoje(), telefone: '', email: '' })
const link = ref<LinkSenha | null>(null)
const enviando = ref(false)

onMounted(async () => {
  if (!id) return
  try {
    const { data } = await api.get<Funcionario>(`/funcionarios/${id}`)
    Object.assign(form, { nome: data.nome, cpf: cpf(data.cpf), dataAdmissao: data.dataAdmissao, telefone: telefone(data.telefone), email: data.email })
  } catch (e) {
    erro(e)
    router.push('/funcionarios')
  }
})

async function salvar() {
  enviando.value = true
  try {
    if (id) {
      await api.put(`/funcionarios/${id}`, form)
      sucesso('Funcionário atualizado')
      router.push('/funcionarios')
    } else {
      const { data } = await api.post<Funcionario>('/funcionarios', form)
      sucesso('Funcionário cadastrado')
      link.value = await gerarLinkSenha(data.id)
    }
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  } finally {
    enviando.value = false
  }
}

function concluir() {
  link.value = null
  router.push('/funcionarios')
}
</script>
