<template>
  <nav class="sidebar sidebar-offcanvas" :class="{ active: aberto }">
    <div class="sidebar-brand-wrapper d-none d-lg-flex align-items-center justify-content-center fixed-top">
      <RouterLink class="sidebar-brand brand-logo" to="/"><img src="/images/logo.svg" alt="BiblioTech" /></RouterLink>
      <RouterLink class="sidebar-brand brand-logo-mini" to="/"><img src="/images/logo-mini.svg" alt="BiblioTech" /></RouterLink>
      <button
        type="button"
        class="btn-recolher"
        :title="recolhido ? 'Expandir menu' : 'Recolher menu'"
        @click="emit('minimizar')"
      >
        <i class="mdi" :class="recolhido ? 'mdi-chevron-right' : 'mdi-chevron-left'"></i>
      </button>
    </div>
    <ul class="nav">
      <template v-for="grupo in grupos" :key="grupo.titulo">
        <li class="nav-item nav-category grupo-titulo" :class="{ fechado: fechados.has(grupo.titulo) }">
          <span class="nav-link" role="button" @click="alternarGrupo(grupo.titulo)">
            {{ grupo.titulo }}
          </span>
        </li>
        <li
          v-for="item in grupo.itens"
          :key="item.rota"
          class="nav-item menu-items grupo-item"
          :class="{ active: ativo(item.rota), oculto: fechados.has(grupo.titulo), 'hover-open': sobre === item.rota }"
          @mouseenter="sobre = item.rota"
          @mouseleave="sobre = null"
        >
          <RouterLink class="nav-link" :to="item.rota" @click="emit('navegou')">
            <span class="menu-icon"><i class="mdi" :class="item.icone"></i></span>
            <span class="menu-title">{{ item.titulo }}</span>
          </RouterLink>
        </li>
      </template>
    </ul>
  </nav>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRoute } from 'vue-router'

defineProps<{ aberto: boolean; recolhido: boolean }>()
const emit = defineEmits<{ navegou: []; minimizar: [] }>()
const route = useRoute()

const grupos = [
  { titulo: 'Geral', itens: [{ titulo: 'Página Inicial', rota: '/', icone: 'mdi-home' }] },
  {
    titulo: 'Circulação',
    itens: [
      { titulo: 'Empréstimos', rota: '/emprestimos', icone: 'mdi-swap-horizontal' },
      { titulo: 'Devolução', rota: '/devolucao', icone: 'mdi-keyboard-return' },
    ],
  },
  {
    titulo: 'Acervo',
    itens: [
      { titulo: 'Livros', rota: '/livros', icone: 'mdi-book-open-page-variant' },
      { titulo: 'Gêneros', rota: '/generos', icone: 'mdi-shape' },
      { titulo: 'Localizações', rota: '/localizacoes', icone: 'mdi-map-marker' },
    ],
  },
  {
    titulo: 'Pessoas',
    itens: [
      { titulo: 'Alunos', rota: '/usuarios', icone: 'mdi-school' },
      { titulo: 'Funcionários', rota: '/funcionarios', icone: 'mdi-account-tie' },
    ],
  },
  {
    titulo: 'Aquisições',
    itens: [
      { titulo: 'Aquisições', rota: '/aquisicoes', icone: 'mdi-book-plus-multiple' },
      { titulo: 'Fornecedores', rota: '/fornecedores', icone: 'mdi-truck' },
      { titulo: 'Doadores', rota: '/doadores', icone: 'mdi-gift' },
    ],
  },
]

const sobre = ref<string | null>(null)

const CHAVE_GRUPOS = 'bibliotech.menu.fechados'
const fechados = reactive(new Set<string>(JSON.parse(localStorage.getItem(CHAVE_GRUPOS) ?? '[]')))

function alternarGrupo(titulo: string) {
  if (fechados.has(titulo)) fechados.delete(titulo)
  else fechados.add(titulo)
  localStorage.setItem(CHAVE_GRUPOS, JSON.stringify([...fechados]))
}

function ativo(rota: string) {
  return rota === '/' ? route.path === '/' : route.path.startsWith(rota)
}
</script>

<style>
.sidebar .grupo-titulo .nav-link {
  cursor: pointer;
  user-select: none;
  transition: color 0.15s ease;
}
.sidebar .grupo-titulo .nav-link:hover {
  color: #fff;
}
.sidebar .sidebar-brand-wrapper {
  z-index: 1031;
}
.btn-recolher {
  position: fixed;
  top: 84px;
  left: 231px;
  z-index: 1040;
  width: 26px;
  height: 26px;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 0;
  border: 1px solid #2c2e33;
  border-radius: 50%;
  background: #191c24;
  color: #6c7293;
  font-size: 1rem;
  cursor: pointer;
  transition:
    left 0.25s ease,
    background-color 0.15s ease,
    color 0.15s ease;
}
.sidebar-icon-only .btn-recolher {
  left: 57px;
}
.btn-recolher:hover {
  background: #0090e7;
  border-color: #0090e7;
  color: #fff;
}
.sidebar .grupo-item {
  max-height: 70px;
  transition:
    max-height 0.25s ease,
    opacity 0.2s ease;
}
body:not(.sidebar-icon-only) .sidebar .grupo-item.oculto {
  max-height: 0;
  opacity: 0;
  overflow: hidden;
  pointer-events: none;
}

/* Menu recolhido: nome em balão ao passar o mouse */
body.sidebar-icon-only .sidebar .nav .nav-item.hover-open .nav-link .menu-title {
  top: 50%;
  bottom: auto;
  left: 66px;
  transform: translateY(-50%);
  width: auto;
  white-space: nowrap;
  padding: 0.35rem 0.75rem;
  border-radius: 6px;
  background: #0f1015;
  border: 1px solid #2c2e33;
  color: #fff;
  font-size: 0.85rem;
  line-height: 1.4;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.4);
  z-index: 1050;
}

/* Menu recolhido: mais espaço entre ícones e divisória entre grupos */
body.sidebar-icon-only .sidebar .nav .nav-item.menu-items {
  margin: 4px 0;
}
body.sidebar-icon-only .sidebar .nav .nav-item.grupo-titulo {
  display: block;
  height: 1px;
  margin: 10px 18px;
  padding: 0;
  background: #2c2e33;
}
body.sidebar-icon-only .sidebar .nav .nav-item.grupo-titulo:first-child {
  display: none;
}
body.sidebar-icon-only .sidebar .nav .nav-item.grupo-titulo .nav-link {
  display: none;
}
</style>
