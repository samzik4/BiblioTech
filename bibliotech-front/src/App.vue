<template>
  <RouterView v-if="route.meta.publica" />
  <div v-else class="container-scroller">
    <MenuLateral :aberto="menuAberto" :recolhido="recolhido" @navegou="menuAberto = false" @minimizar="minimizar" />
    <div class="container-fluid page-body-wrapper">
      <BarraSuperior @alternar="menuAberto = !menuAberto" />
      <div class="main-panel">
        <div class="content-wrapper">
          <RouterView :key="route.fullPath" />
        </div>
        <footer class="footer">
          <div class="d-sm-flex justify-content-center">
            <span class="text-muted">BiblioTech — Escola Estadual de Ensino Fundamental Monteiro Lobato</span>
          </div>
        </footer>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRoute } from 'vue-router'
import MenuLateral from '@/components/layout/MenuLateral.vue'
import BarraSuperior from '@/components/layout/BarraSuperior.vue'

const route = useRoute()
const menuAberto = ref(false)

const recolhido = ref(false)

function minimizar() {
  recolhido.value = document.body.classList.toggle('sidebar-icon-only')
}
</script>
