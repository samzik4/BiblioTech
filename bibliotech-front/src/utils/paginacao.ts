import { computed, ref, watch, type Ref } from 'vue'

export function usePaginacao<T>(itens: Ref<T[]>, porPagina = 10) {
  const pagina = ref(1)
  const totalPaginas = computed(() => Math.max(1, Math.ceil(itens.value.length / porPagina)))
  const visiveis = computed(() => itens.value.slice((pagina.value - 1) * porPagina, pagina.value * porPagina))
  watch(totalPaginas, (t) => {
    if (pagina.value > t) pagina.value = t
  })
  return { pagina, totalPaginas, visiveis }
}
