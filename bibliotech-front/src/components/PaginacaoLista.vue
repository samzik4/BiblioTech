<template>
  <nav v-if="total > 1" class="paginacao">
    <button class="pag-btn" title="Anterior" :disabled="modelValue === 1" @click="emit('update:modelValue', modelValue - 1)">
      <i class="mdi mdi-chevron-left"></i>
    </button>
    <button
      v-for="p in total"
      :key="p"
      class="pag-btn"
      :class="{ ativo: p === modelValue }"
      @click="emit('update:modelValue', p)"
    >
      {{ p }}
    </button>
    <button class="pag-btn" title="Próxima" :disabled="modelValue === total" @click="emit('update:modelValue', modelValue + 1)">
      <i class="mdi mdi-chevron-right"></i>
    </button>
  </nav>
</template>

<script setup lang="ts">
defineProps<{ modelValue: number; total: number }>()
const emit = defineEmits<{ 'update:modelValue': [valor: number] }>()
</script>

<style scoped>
.paginacao {
  display: flex;
  justify-content: center;
  flex-wrap: wrap;
  gap: 4px;
  margin-top: 1.25rem;
}
.pag-btn {
  min-width: 32px;
  height: 32px;
  padding: 0 0.5rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border: 0;
  border-radius: 6px;
  background: rgba(255, 255, 255, 0.04);
  color: #6c7293;
  font-size: 0.85rem;
  cursor: pointer;
  transition:
    background-color 0.15s ease,
    color 0.15s ease;
}
.pag-btn i {
  font-size: 1.1rem;
  margin: 0;
}
.pag-btn:hover:not(:disabled):not(.ativo) {
  background: rgba(255, 255, 255, 0.1);
  color: #fff;
}
.pag-btn.ativo {
  background: #0090e7;
  color: #fff;
  font-weight: 600;
}
.pag-btn:disabled {
  opacity: 0.35;
  cursor: default;
}
</style>
