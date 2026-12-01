<template>
  <div ref="raiz" class="campo-select" :class="{ aberto, desabilitado: disabled }" @keydown="aoTeclar">
    <button
      ref="gatilho"
      type="button"
      class="form-control campo-select-gatilho"
      :disabled="disabled"
      :aria-expanded="aberto"
      @click="alternar"
    >
      <span :class="{ 'campo-select-placeholder': !selecionada }">{{ selecionada?.rotulo ?? placeholder }}</span>
      <i class="mdi mdi-chevron-down campo-select-seta"></i>
    </button>
    <!-- Input invisível só para a validação nativa do formulário (required) -->
    <input
      v-if="required"
      class="campo-select-validacao"
      tabindex="-1"
      aria-hidden="true"
      :value="selecionada ? 'ok' : ''"
      required
      @focus="gatilho?.focus()"
    />

    <Teleport to="body">
      <div v-if="aberto" ref="painel" class="campo-select-painel" :style="posicao" @mousedown.prevent>
        <div v-if="temBusca" class="campo-select-busca">
          <i class="mdi mdi-magnify"></i>
          <input ref="campoBusca" v-model="termo" type="text" placeholder="Pesquisar..." @mousedown.stop />
        </div>
        <ul class="campo-select-lista" role="listbox">
          <li
            v-for="(o, i) in filtradas"
            :key="String(o.valor)"
            role="option"
            :aria-selected="o.valor === modelValue"
            class="campo-select-opcao"
            :class="{ ativa: i === destaque, escolhida: o.valor === modelValue }"
            @mouseenter="destaque = i"
            @click="escolher(o)"
          >
            <span>{{ o.rotulo }}</span>
            <small v-if="o.detalhe">{{ o.detalhe }}</small>
          </li>
          <li v-if="!filtradas.length" class="campo-select-vazio">Nenhum resultado</li>
        </ul>
      </div>
    </Teleport>
  </div>
</template>

<script setup lang="ts" generic="T extends string | number | null">
import { computed, nextTick, onBeforeUnmount, ref } from 'vue'

export interface OpcaoSelect<V> {
  valor: V
  rotulo: string
  detalhe?: string
}

/**
 * Select padrão do sistema (substitui o <select> do navegador).
 * Mostra 5 opções por vez com rolagem; com muitas opções ganha campo de pesquisa.
 */
const props = withDefaults(
  defineProps<{
    modelValue: T
    opcoes: OpcaoSelect<T>[]
    placeholder?: string
    required?: boolean
    disabled?: boolean
    pesquisavel?: boolean
  }>(),
  { placeholder: 'Selecione...', required: false, disabled: false, pesquisavel: undefined },
)
const emit = defineEmits<{ 'update:modelValue': [valor: T]; change: [valor: T] }>()

const raiz = ref<HTMLElement>()
const gatilho = ref<HTMLButtonElement>()
const painel = ref<HTMLElement>()
const campoBusca = ref<HTMLInputElement>()
const aberto = ref(false)
const termo = ref('')
const destaque = ref(0)
const posicao = ref<Record<string, string>>({})

const selecionada = computed(() => props.opcoes.find((o) => o.valor === props.modelValue))
const temBusca = computed(() => props.pesquisavel ?? props.opcoes.length > 6)

const normalizar = (t: string) => t.normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase()
const filtradas = computed(() => {
  const t = normalizar(termo.value.trim())
  if (!t) return props.opcoes
  return props.opcoes.filter((o) => normalizar(`${o.rotulo} ${o.detalhe ?? ''}`).includes(t))
})

function posicionar() {
  const r = gatilho.value!.getBoundingClientRect()
  const alturaPainel = 260
  const abreParaCima = window.innerHeight - r.bottom < alturaPainel && r.top > alturaPainel
  posicao.value = {
    left: `${r.left}px`,
    width: `${r.width}px`,
    ...(abreParaCima ? { bottom: `${window.innerHeight - r.top + 4}px` } : { top: `${r.bottom + 4}px` }),
  }
}

async function abrir() {
  if (props.disabled) return
  posicionar()
  termo.value = ''
  aberto.value = true
  destaque.value = Math.max(0, filtradas.value.findIndex((o) => o.valor === props.modelValue))
  document.addEventListener('mousedown', aoClicarFora)
  window.addEventListener('scroll', aoRolar, true)
  window.addEventListener('resize', fechar)
  await nextTick()
  if (temBusca.value) campoBusca.value?.focus()
  rolarParaDestaque()
}

function fechar() {
  aberto.value = false
  document.removeEventListener('mousedown', aoClicarFora)
  window.removeEventListener('scroll', aoRolar, true)
  window.removeEventListener('resize', fechar)
}

function alternar() {
  if (aberto.value) fechar()
  else abrir()
}

function escolher(o: OpcaoSelect<T>) {
  emit('update:modelValue', o.valor)
  emit('change', o.valor)
  fechar()
  gatilho.value?.focus()
}

function aoClicarFora(e: MouseEvent) {
  const alvo = e.target as Node
  if (!raiz.value?.contains(alvo) && !painel.value?.contains(alvo)) fechar()
}

/** Rolar a lista do próprio painel não fecha; rolar a página fecha. */
function aoRolar(e: Event) {
  if (painel.value?.contains(e.target as Node)) return
  fechar()
}

function rolarParaDestaque() {
  nextTick(() => painel.value?.querySelectorAll('.campo-select-opcao')[destaque.value]?.scrollIntoView({ block: 'nearest' }))
}

function aoTeclar(e: KeyboardEvent) {
  if (!aberto.value) {
    if (['ArrowDown', 'Enter', ' '].includes(e.key) && e.target === gatilho.value) {
      e.preventDefault()
      abrir()
    }
    return
  }
  // Com o painel aberto, as teclas são dele (ESC não fecha o modal de trás)
  e.stopPropagation()
  if (e.key === 'Escape') {
    e.preventDefault()
    fechar()
    gatilho.value?.focus()
  } else if (e.key === 'ArrowDown') {
    e.preventDefault()
    destaque.value = Math.min(destaque.value + 1, filtradas.value.length - 1)
    rolarParaDestaque()
  } else if (e.key === 'ArrowUp') {
    e.preventDefault()
    destaque.value = Math.max(destaque.value - 1, 0)
    rolarParaDestaque()
  } else if (e.key === 'Enter') {
    e.preventDefault()
    const o = filtradas.value[destaque.value]
    if (o) escolher(o)
  } else if (e.key === 'Tab') {
    fechar()
  }
}

onBeforeUnmount(fechar)
</script>

<style scoped>
.campo-select {
  position: relative;
}
.campo-select-gatilho {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.5rem;
  width: 100%;
  text-align: left;
  cursor: pointer;
}
.campo-select-gatilho > span {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.campo-select-gatilho:disabled {
  cursor: not-allowed;
  opacity: 0.55;
}
.campo-select.aberto .campo-select-gatilho {
  border-color: #0090e7;
}
.campo-select-placeholder {
  color: #6c7293;
}
.campo-select-seta {
  flex-shrink: 0;
  color: #6c7293;
  font-size: 1.1rem;
  transition: transform 0.15s ease;
}
.campo-select.aberto .campo-select-seta {
  transform: rotate(180deg);
}
.campo-select-validacao {
  position: absolute;
  left: 50%;
  bottom: 0;
  width: 1px;
  height: 1px;
  opacity: 0;
  pointer-events: none;
}
</style>

<style>
/* Painel fica no <body> (Teleport) para não ser cortado por modais */
.campo-select-painel {
  position: fixed;
  z-index: 2000;
  overflow: hidden;
  border: 1px solid #2c2e33;
  border-radius: 8px;
  background: #191c24;
  box-shadow: 0 10px 28px rgba(0, 0, 0, 0.5);
}
.campo-select-busca {
  position: relative;
  display: flex;
  align-items: center;
  padding: 0.4rem;
  border-bottom: 1px solid #2c2e33;
}
.campo-select-busca .mdi {
  position: absolute;
  left: 0.9rem;
  color: #6c7293;
}
.campo-select-busca input {
  width: 100%;
  height: 32px;
  padding: 0 0.6rem 0 2rem;
  border: 0;
  border-radius: 6px;
  outline: none;
  background: #0f1015;
  color: #fff;
  font-size: 0.85rem;
}
.campo-select-lista {
  /* 5 opções visíveis; o resto rola */
  max-height: 200px;
  margin: 0;
  padding: 0.25rem;
  overflow-y: auto;
  list-style: none;
}
.campo-select-opcao {
  display: flex;
  flex-direction: column;
  justify-content: center;
  min-height: 38px;
  padding: 0.35rem 0.65rem;
  border-radius: 6px;
  color: #e4e6f0;
  font-size: 0.875rem;
  cursor: pointer;
}
.campo-select-opcao small {
  color: #6c7293;
  font-size: 0.75rem;
}
.campo-select-opcao.ativa {
  background: rgba(255, 255, 255, 0.06);
}
.campo-select-opcao.escolhida {
  color: #4fb3f6;
}
.campo-select-vazio {
  padding: 0.6rem 0.65rem;
  color: #6c7293;
  font-size: 0.85rem;
}
</style>
