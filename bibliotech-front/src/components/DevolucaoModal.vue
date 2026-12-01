<template>
  <ModalJanela :aberto="!!emprestimo" titulo="Registrar Devolução" @fechar="emit('fechar')">
    <template v-if="emprestimo">
      <p class="mb-1"><span class="text-muted">Usuário:</span> {{ emprestimo.usuario }} ({{ emprestimo.matricula }})</p>
      <p class="mb-1"><span class="text-muted">Livro:</span> {{ emprestimo.livro }}</p>
      <p class="mb-1"><span class="text-muted">Exemplar:</span> {{ emprestimo.codigoExemplar }}</p>
      <p class="mb-3"><span class="text-muted">Devolução prevista:</span> {{ data(emprestimo.dataPrevista) }}</p>
      <div class="form-group">
        <label>Data da devolução</label>
        <input v-model="dataDevolucao" type="date" class="form-control" :min="emprestimo.dataEmprestimo" :max="hoje()" />
      </div>
      <div v-if="atraso > 0" class="alert alert-danger mb-0">
        Devolução com {{ atraso }} dia(s) de atraso. Será aplicada penalidade de {{ atraso * 2 }} dia(s) sem novos empréstimos.
      </div>
      <div v-else class="alert alert-success mb-0">Devolução dentro do prazo.</div>
    </template>
    <template #rodape>
      <button class="btn btn-cancelar" @click="emit('fechar')">Cancelar</button>
      <button class="btn btn-primary" :disabled="enviando" @click="salvar">Salvar</button>
    </template>
  </ModalJanela>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import ModalJanela from './ModalJanela.vue'
import { api } from '@/services/api'
import { erro, sucesso } from '@/utils/alertas'
import { data, hoje } from '@/utils/formatos'
import type { Emprestimo } from '@/types'

const props = defineProps<{ emprestimo: Emprestimo | null }>()
const emit = defineEmits<{ fechar: []; devolvido: [emprestimo: Emprestimo] }>()
const dataDevolucao = ref(hoje())
const enviando = ref(false)

watch(
  () => props.emprestimo,
  () => (dataDevolucao.value = hoje()),
)

const atraso = computed(() => {
  if (!props.emprestimo || !dataDevolucao.value) return 0
  const dias = (Date.parse(dataDevolucao.value) - Date.parse(props.emprestimo.dataPrevista)) / 86400000
  return Math.max(0, Math.round(dias))
})

async function salvar() {
  if (!props.emprestimo) return
  enviando.value = true
  try {
    const { data: r } = await api.post<Emprestimo>(`/emprestimos/${props.emprestimo.id}/devolucao`, { dataDevolucao: dataDevolucao.value })
    sucesso(r.penalidade ? `Devolução registrada. Penalidade até ${data(r.penalidade.dataFim)}` : 'Devolução registrada')
    emit('devolvido', r)
  } catch (e) {
    erro(e, 'Não foi possível registrar')
  } finally {
    enviando.value = false
  }
}
</script>
