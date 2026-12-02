<template>
  <div class="acoes">
    <slot />
    <button v-if="ver" type="button" class="btn-acao info" :title="gerenciar ? 'Gerenciar' : 'Visualizar'" @click="emit('ver')">
      <i class="mdi" :class="gerenciar ? 'mdi-folder-open-outline' : 'mdi-eye-outline'"></i>
    </button>
    <button v-if="editar" type="button" class="btn-acao sucesso" title="Editar" @click="emit('editar')">
      <i class="mdi mdi-pencil-outline"></i>
    </button>
    <button v-if="excluir" type="button" class="btn-acao perigo" title="Excluir" @click="emit('excluir')">
      <i class="mdi mdi-trash-can-outline"></i>
    </button>
  </div>
</template>

<script setup lang="ts">
/** gerenciar: o botão de "ver" abre uma página de gerenciamento (ícone de pasta) em vez de só visualizar (olho). */
withDefaults(defineProps<{ ver?: boolean; editar?: boolean; excluir?: boolean; gerenciar?: boolean }>(), {
  ver: true,
  editar: true,
  excluir: true,
  gerenciar: false,
})
const emit = defineEmits<{ ver: []; editar: []; excluir: [] }>()
</script>
