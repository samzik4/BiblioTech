<template>
  <div class="form-group">
    <label>Vincular a aluno</label>
    <CampoSelect
      :model-value="modelValue"
      :opcoes="[{ valor: null, rotulo: 'Não vincular (doador externo)' }, ...alunos.map((a) => ({ valor: a.id, rotulo: a.nome, detalhe: `Matrícula ${a.matricula}` }))]"
      @change="trocar"
    />
    <small class="text-muted">Se o doador for aluno, selecione-o para preencher nome, telefone e e-mail.</small>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { onMounted, ref } from 'vue'
import { api } from '@/services/api'
import type { Usuario } from '@/types'

defineProps<{ modelValue: number | null }>()
const emit = defineEmits<{ 'update:modelValue': [id: number | null]; selecionado: [aluno: Usuario | null] }>()
const alunos = ref<Usuario[]>([])

onMounted(async () => {
  alunos.value = (await api.get<Usuario[]>('/usuarios')).data
})

function trocar(id: number | null) {
  const aluno = alunos.value.find((a) => a.id === id) ?? null
  emit('update:modelValue', aluno?.id ?? null)
  emit('selecionado', aluno)
}
</script>
