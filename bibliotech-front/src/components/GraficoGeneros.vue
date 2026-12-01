<template>
  <div class="grafico">
    <canvas ref="canvas"></canvas>
  </div>
</template>

<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { BarController, BarElement, CategoryScale, Chart, LinearScale, Tooltip } from 'chart.js'

Chart.register(BarController, BarElement, CategoryScale, LinearScale, Tooltip)

const props = defineProps<{ dados: { genero: string; total: number }[] }>()
const canvas = ref<HTMLCanvasElement>()
let grafico: Chart | null = null

function desenhar() {
  grafico?.destroy()
  if (!canvas.value) return
  grafico = new Chart(canvas.value, {
    type: 'bar',
    data: {
      labels: props.dados.map((d) => d.genero),
      datasets: [{ data: props.dados.map((d) => d.total), backgroundColor: '#0090e7', borderRadius: 4, maxBarThickness: 28 }],
    },
    options: {
      indexAxis: 'y',
      responsive: true,
      maintainAspectRatio: false,
      plugins: { legend: { display: false } },
      scales: {
        x: { beginAtZero: true, ticks: { color: '#6c7293', precision: 0 }, grid: { color: '#2c2e33' } },
        y: { ticks: { color: '#ffffff' }, grid: { display: false } },
      },
    },
  })
}

onMounted(desenhar)
watch(() => props.dados, desenhar)
onBeforeUnmount(() => grafico?.destroy())
</script>

<style scoped>
.grafico {
  position: relative;
  height: 240px;
}
</style>
