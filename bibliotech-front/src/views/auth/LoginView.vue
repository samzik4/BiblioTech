<template>
  <AuthLayout titulo="Entrar">
    <div v-if="route.query.expirou" class="alert alert-warning py-2">Sua sessão expirou. Entre novamente.</div>
    <form @submit.prevent="entrarNoSistema">
      <div class="form-group">
        <label>E-mail</label>
        <input v-model="form.email" type="email" class="form-control p_input" autocomplete="username" required />
      </div>
      <div class="form-group">
        <label>Senha</label>
        <input v-model="form.senha" type="password" class="form-control p_input" autocomplete="current-password" required />
      </div>
      <div class="text-center">
        <button type="submit" class="btn btn-primary btn-block enter-btn" :disabled="enviando">
          {{ enviando ? 'Entrando...' : 'Entrar' }}
        </button>
      </div>
    </form>
  </AuthLayout>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AuthLayout from './AuthLayout.vue'
import { api } from '@/services/api'
import { entrar } from '@/services/sessao'
import { erro } from '@/utils/alertas'

const route = useRoute()
const router = useRouter()
const form = reactive({ email: '', senha: '' })
const enviando = ref(false)

async function entrarNoSistema() {
  enviando.value = true
  try {
    const { data } = await api.post('/auth/login', form)
    entrar(data.token, data.expira, data.funcionario)
    router.push((route.query.voltar as string) || '/')
  } catch (e) {
    erro(e, 'Falha no login')
  } finally {
    enviando.value = false
  }
}
</script>
