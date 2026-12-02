<template>
  <AuthLayout>
    <div v-if="senhaDefinida" class="alert alert-success py-2">Senha definida! Clique em Entrar para acessar.</div>
    <div v-else-if="route.query.expirou" class="alert alert-warning py-2">Sua sessão expirou. Entre novamente.</div>
    <form @submit.prevent="entrarNoSistema">
      <div class="form-group">
        <label for="email">E-mail</label>
        <div class="campo-icone">
          <i class="mdi mdi-email-outline"></i>
          <input id="email" v-model="form.email" type="email" class="form-control" placeholder="seu@email.com" autocomplete="username" required />
        </div>
      </div>
      <div class="form-group">
        <label for="senha">Senha</label>
        <div class="campo-icone">
          <i class="mdi mdi-lock-outline"></i>
          <input
            id="senha"
            v-model="form.senha"
            :type="verSenha ? 'text' : 'password'"
            class="form-control"
            placeholder="Sua senha"
            autocomplete="current-password"
            required
          />
          <button type="button" class="ver-senha" :title="verSenha ? 'Ocultar senha' : 'Mostrar senha'" @click="verSenha = !verSenha">
            <i class="mdi" :class="verSenha ? 'mdi-eye-off-outline' : 'mdi-eye-outline'"></i>
          </button>
        </div>
      </div>
      <button type="submit" class="btn btn-primary btn-block enter-btn" :disabled="enviando">
        {{ enviando ? 'Entrando...' : 'Entrar' }}
      </button>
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
// Vindo da tela de definir senha: e-mail e senha chegam pelo estado da navegação (não ficam na URL)
const vindo = (history.state ?? {}) as { email?: string; senha?: string; senhaDefinida?: boolean }
const form = reactive({ email: vindo.email ?? '', senha: vindo.senha ?? '' })
const senhaDefinida = !!vindo.senhaDefinida
const enviando = ref(false)
const verSenha = ref(false)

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

<style scoped>
label {
  font-size: 0.85rem;
  color: #a1a6c0;
}
.campo-icone {
  position: relative;
  display: flex;
  align-items: center;
}
.campo-icone > .mdi {
  position: absolute;
  left: 0.9rem;
  color: #6c7293;
  font-size: 1.15rem;
  pointer-events: none;
}
.campo-icone .form-control {
  height: 46px;
  padding-left: 2.6rem;
  padding-right: 2.6rem;
  border: 1px solid #2c2e33;
  border-radius: 10px;
  background: #0f1015;
}
.campo-icone .form-control:focus {
  border-color: #0090e7;
}
/* Autopreenchimento no tom do campo do login */
.campo-icone .form-control:-webkit-autofill,
.campo-icone .form-control:-webkit-autofill:hover,
.campo-icone .form-control:-webkit-autofill:focus {
  -webkit-box-shadow: 0 0 0 1000px #0f1015 inset;
  box-shadow: 0 0 0 1000px #0f1015 inset;
}
.ver-senha {
  position: absolute;
  right: 0.6rem;
  display: flex;
  padding: 0.25rem;
  border: 0;
  background: transparent;
  color: #6c7293;
  font-size: 1.15rem;
  cursor: pointer;
}
.ver-senha:hover {
  color: #fff;
}
.enter-btn {
  height: 46px;
  margin-top: 1.75rem;
  border-radius: 10px;
}
</style>
