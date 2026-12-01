<template>
  <nav class="navbar p-0 fixed-top d-flex flex-row">
    <div class="navbar-brand-wrapper d-flex d-lg-none align-items-center justify-content-center">
      <RouterLink class="navbar-brand brand-logo-mini" to="/"><img src="/images/logo-mini.svg" alt="BiblioTech" /></RouterLink>
    </div>
    <div class="navbar-menu-wrapper flex-grow d-flex align-items-stretch">
      <ul class="navbar-nav w-100">
        <li class="nav-item w-100">
          <form class="nav-link d-none d-lg-flex busca" @submit.prevent="pesquisar">
            <i class="mdi mdi-magnify busca-icone"></i>
            <input v-model="termo" type="text" class="form-control" placeholder="Pesquisar livro por título, autor ou ISBN" />
          </form>
        </li>
      </ul>
      <ul class="navbar-nav navbar-nav-right">
        <li class="nav-item d-none d-lg-block">
          <RouterLink class="btn-novo-emprestimo" to="/emprestimos/novo">
            <i class="mdi mdi-plus"></i> Novo empréstimo
          </RouterLink>
        </li>
        <li ref="perfil" class="nav-item dropdown" :class="{ show: menuAberto }">
          <a class="nav-link" href="#" :title="sessao.funcionario?.nome" @click.prevent="menuAberto = !menuAberto">
            <span class="avatar-usuario" :class="{ ativo: menuAberto }">{{ iniciais }}</span>
          </a>
          <div class="dropdown-menu dropdown-menu-right navbar-dropdown menu-perfil" :class="{ show: menuAberto }">
            <div class="menu-perfil-cabecalho">
              <div class="menu-perfil-avatar">{{ iniciais }}</div>
              <div class="menu-perfil-dados">
                <strong>{{ sessao.funcionario?.nome }}</strong>
                <small>{{ sessao.funcionario?.email }}</small>
              </div>
            </div>
            <a class="menu-perfil-sair" href="#" @click.prevent="desconectar">
              <i class="mdi mdi-logout"></i> Sair
            </a>
          </div>
        </li>
      </ul>
      <button class="navbar-toggler navbar-toggler-right d-lg-none align-self-center" type="button" @click="emit('alternar')">
        <span class="mdi mdi-format-line-spacing"></span>
      </button>
    </div>
  </nav>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { sair, sessao } from '@/services/sessao'

const emit = defineEmits<{ alternar: [] }>()
const router = useRouter()
const termo = ref('')
const menuAberto = ref(false)
const perfil = ref<HTMLElement>()

const iniciais = computed(() =>
  (sessao.funcionario?.nome ?? '')
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0]!.toUpperCase())
    .join(''),
)

function fecharAoClicarFora(e: MouseEvent) {
  if (menuAberto.value && !perfil.value?.contains(e.target as Node)) menuAberto.value = false
}
onMounted(() => document.addEventListener('click', fecharAoClicarFora))
onBeforeUnmount(() => document.removeEventListener('click', fecharAoClicarFora))

function pesquisar() {
  router.push({ path: '/livros', query: termo.value ? { busca: termo.value } : {} })
  termo.value = ''
}

function desconectar() {
  menuAberto.value = false
  sair()
  router.push('/login')
}
</script>

<style scoped>
.navbar-nav-right {
  align-items: center;
  gap: 0.75rem;
}
.busca {
  position: relative;
  align-items: center;
  max-width: 520px;
}
.busca-icone {
  position: absolute;
  left: 0.85rem;
  color: #6c7293;
  font-size: 1.15rem;
  pointer-events: none;
}
.busca .form-control {
  height: 38px;
  padding-left: 2.4rem;
  border-radius: 8px;
  background: #0f1015;
  border: 1px solid #2c2e33;
}
.busca .form-control:focus {
  border-color: #0090e7;
}
.btn-novo-emprestimo {
  display: inline-flex;
  align-items: center;
  gap: 0.35rem;
  height: 36px;
  padding: 0 0.9rem;
  border-radius: 8px;
  background: rgba(0, 144, 231, 0.14);
  color: #4fb3f6;
  font-size: 0.85rem;
  font-weight: 500;
  text-decoration: none;
  white-space: nowrap;
  transition:
    background-color 0.15s ease,
    color 0.15s ease;
}
.btn-novo-emprestimo i {
  font-size: 1.1rem;
}
.btn-novo-emprestimo:hover {
  background: #0090e7;
  color: #fff;
}
.avatar-usuario {
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
  background: #0090e7;
  color: #fff;
  font-size: 0.85rem;
  font-weight: 600;
  transition: box-shadow 0.15s ease;
}
.avatar-usuario:hover,
.avatar-usuario.ativo {
  box-shadow: 0 0 0 3px rgba(0, 144, 231, 0.3);
}
.menu-perfil {
  min-width: 240px;
  padding: 0;
  overflow: hidden;
}
.menu-perfil-cabecalho {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.9rem 1rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
}
.menu-perfil-avatar {
  flex-shrink: 0;
  width: 38px;
  height: 38px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #0090e7;
  color: #fff;
  font-weight: 600;
  font-size: 0.9rem;
}
.menu-perfil-dados {
  display: flex;
  flex-direction: column;
  min-width: 0;
}
.menu-perfil-dados strong {
  color: #fff;
  font-size: 0.9rem;
}
.menu-perfil-dados small {
  color: #6c7293;
  font-size: 0.78rem;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.menu-perfil-sair {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.65rem 1rem;
  color: #fc424a;
  font-size: 0.875rem;
  text-decoration: none;
}
.menu-perfil-sair:hover {
  background: rgba(252, 66, 74, 0.1);
  color: #fc424a;
}
.menu-perfil-sair .mdi {
  font-size: 1.1rem;
}
</style>
