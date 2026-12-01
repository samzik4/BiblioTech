<template>
  <Teleport to="body">
    <div v-if="aberto" class="modal d-block" tabindex="-1" @mousedown.self="emit('fechar')">
      <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" :class="tamanho ? `modal-${tamanho}` : ''">
        <div class="modal-content">
          <div class="modal-header">
            <h4 class="modal-title">{{ titulo }}</h4>
            <button type="button" class="close text-white" aria-label="Fechar" @click="emit('fechar')">
              <span aria-hidden="true">&times;</span>
            </button>
          </div>
          <div class="modal-body">
            <slot />
          </div>
          <div v-if="$slots.rodape" class="modal-footer">
            <slot name="rodape" />
          </div>
        </div>
      </div>
    </div>
    <div v-if="aberto" class="modal-backdrop show"></div>
  </Teleport>
</template>

<script lang="ts">
/** Pilha de modais abertos: o ESC fecha só o que está por cima. */
const pilha: symbol[] = []
</script>

<script setup lang="ts">
import { onBeforeUnmount, watch } from 'vue'
import Swal from 'sweetalert2'

const props = defineProps<{ aberto: boolean; titulo: string; tamanho?: 'sm' | 'lg' | 'xl' }>()
const emit = defineEmits<{ fechar: [] }>()
const eu = Symbol()

function aoTeclar(e: KeyboardEvent) {
  if (e.key !== 'Escape' || pilha[pilha.length - 1] !== eu || Swal.isVisible()) return
  emit('fechar')
}

function sair() {
  const i = pilha.indexOf(eu)
  if (i >= 0) pilha.splice(i, 1)
  document.removeEventListener('keydown', aoTeclar)
}

watch(
  () => props.aberto,
  (aberto) => {
    if (aberto) {
      pilha.push(eu)
      document.addEventListener('keydown', aoTeclar)
    } else {
      sair()
    }
  },
  { immediate: true },
)

onBeforeUnmount(sair)
</script>
