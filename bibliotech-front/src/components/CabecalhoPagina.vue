<template>
  <div class="page-header d-flex flex-wrap justify-content-between align-items-center">
    <div>
      <h3 class="page-title mb-1">{{ titulo }}</h3>
      <p v-if="subtitulo" class="text-muted mb-0">{{ subtitulo }}</p>
    </div>
    <div class="d-flex flex-wrap acoes">
      <slot />
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{ titulo: string; subtitulo?: string }>()
</script>

<style scoped>
.acoes {
  gap: 8px;
}
</style>
