<template>
  <AuthLayout>
    <div v-if="carregando" class="text-center text-muted">Validando link...</div>
    <div v-else-if="invalido" class="text-center">
      <i class="mdi mdi-link-off icone-erro"></i>
      <p class="mb-1"><strong>Link inválido ou expirado</strong></p>
      <p class="text-muted mb-4">Peça um novo link ao responsável pelo sistema.</p>
      <RouterLink to="/login" class="btn btn-secondary">Ir para o login</RouterLink>
    </div>
    <form v-else @submit.prevent="salvar">
      <p class="boas-vindas">
        Olá, <strong>{{ info?.nome }}</strong>! Defina a senha que você vai usar para entrar com
        <strong>{{ info?.email }}</strong>.
      </p>
      <div class="form-group">
        <label for="senha">Nova senha</label>
        <div class="campo-icone">
          <i class="mdi mdi-lock-outline"></i>
          <input
            id="senha"
            v-model="senha"
            :type="ver ? 'text' : 'password'"
            class="form-control"
            placeholder="Mínimo de 6 caracteres"
            minlength="6"
            autocomplete="new-password"
            required
          />
          <button type="button" class="ver-senha" :title="ver ? 'Ocultar senha' : 'Mostrar senha'" @click="ver = !ver">
            <i class="mdi" :class="ver ? 'mdi-eye-off-outline' : 'mdi-eye-outline'"></i>
          </button>
        </div>
      </div>
      <div class="form-group">
        <label for="confirmar">Confirmar senha</label>
        <div class="campo-icone">
          <i class="mdi mdi-lock-outline"></i>
          <input
            id="confirmar"
            v-model="confirmacao"
            :type="ver ? 'text' : 'password'"
            class="form-control"
            placeholder="Repita a senha"
            autocomplete="new-password"
            required
          />
        </div>
        <small v-if="confirmacao && confirmacao !== senha" class="text-danger">As senhas não conferem.</small>
      </div>
      <button type="submit" class="btn btn-primary btn-block enter-btn" :disabled="enviando || senha.length < 6 || senha !== confirmacao">
        {{ enviando ? 'Salvando...' : 'Definir senha' }}
      </button>
    </form>
  </AuthLayout>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AuthLayout from './AuthLayout.vue'
import { api } from '@/services/api'
import { sair } from '@/services/sessao'
import { erro } from '@/utils/alertas'

const route = useRoute()
const router = useRouter()
const token = (route.query.token as string) ?? ''
const info = ref<{ nome: string; email: string } | null>(null)
const carregando = ref(true)
const invalido = ref(false)
const senha = ref('')
const confirmacao = ref('')
const ver = ref(false)
const enviando = ref(false)

onMounted(async () => {
  try {
    info.value = (await api.get(`/auth/definir-senha/${encodeURIComponent(token)}`)).data
  } catch {
    invalido.value = true
  } finally {
    carregando.value = false
  }
})

async function salvar() {
  enviando.value = true
  try {
    const { data } = await api.post('/auth/redefinir-senha', { token, novaSenha: senha.value })
    // Encerra qualquer sessão aberta neste navegador e leva ao login já preenchido
    sair()
    router.push({ path: '/login', state: { email: data.email, senha: senha.value, senhaDefinida: true } })
  } catch (e) {
    erro(e, 'Não foi possível definir a senha')
  } finally {
    enviando.value = false
  }
}
</script>

<style scoped>
.boas-vindas {
  margin-bottom: 1.5rem;
  color: #a1a6c0;
  font-size: 0.9rem;
  line-height: 1.5;
}
.boas-vindas strong {
  color: #fff;
}
.icone-erro {
  font-size: 2.5rem;
  color: #fc424a;
}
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
