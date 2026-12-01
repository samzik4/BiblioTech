<template>
  <div class="filtro-busca">
    <div class="filtro-campo">
      <i class="mdi mdi-magnify"></i>
      <input v-model="texto" type="text" class="form-control" :placeholder="placeholder" />
      <button v-if="texto" type="button" class="filtro-limpar" title="Limpar" @click="texto = ''">
        <i class="mdi mdi-close"></i>
      </button>
    </div>
    <slot />
  </div>
</template>

<script setup lang="ts">
import { onBeforeUnmount, ref, watch } from 'vue'

/**
 * Campo de pesquisa padrão das listagens.
 * Só repassa o termo (v-model) quando tem 3+ caracteres ou fica vazio, com um pequeno atraso
 * para não disparar a cada tecla. Filtros extras (selects) entram pelo slot, ao lado do campo.
 */
const MINIMO = 3
const ATRASO_MS = 350

const props = defineProps<{ modelValue: string; placeholder?: string }>()
const emit = defineEmits<{ 'update:modelValue': [valor: string] }>()

const texto = ref(props.modelValue)
let timer: ReturnType<typeof setTimeout> | undefined

watch(texto, (valor) => {
  clearTimeout(timer)
  const termo = valor.trim()
  if (termo.length > 0 && termo.length < MINIMO) return
  timer = setTimeout(() => {
    if (termo !== props.modelValue) emit('update:modelValue', termo)
  }, ATRASO_MS)
})

watch(
  () => props.modelValue,
  (valor) => {
    if (valor !== texto.value.trim()) texto.value = valor
  },
)

onBeforeUnmount(() => clearTimeout(timer))
</script>

<style scoped>
.filtro-busca {
  display: flex;
  flex-wrap: wrap;
  gap: 0.75rem;
  margin-bottom: 1rem;
}
.filtro-campo {
  position: relative;
  flex: 1 1 280px;
  display: flex;
  align-items: center;
}
.filtro-campo > .mdi-magnify {
  position: absolute;
  left: 0.85rem;
  color: #6c7293;
  font-size: 1.15rem;
  pointer-events: none;
}
.filtro-campo .form-control {
  padding-left: 2.4rem;
  padding-right: 2.2rem;
}
.filtro-limpar {
  position: absolute;
  right: 0.5rem;
  display: flex;
  padding: 0.2rem;
  border: 0;
  border-radius: 4px;
  background: transparent;
  color: #6c7293;
  cursor: pointer;
}
.filtro-limpar:hover {
  color: #fff;
}
.filtro-busca :slotted(.campo-select) {
  flex: 0 0 220px;
  width: 220px;
}
.filtro-busca :slotted(.form-control),
.filtro-campo .form-control {
  height: 40px;
  border-radius: 8px;
}
@media (max-width: 767px) {
  .filtro-busca :slotted(.campo-select) {
    flex: 1 1 100%;
    width: 100%;
  }
}
</style>
