<template>
  <ModalJanela :aberto="!!link" titulo="Link para definir senha" @fechar="emit('fechar')">
    <p class="mb-3">
      Envie este link para <strong>{{ nome }}</strong>. Ao abrir, o funcionário escolhe a própria senha e já entra no sistema.
    </p>
    <div class="link-caixa">
      <input :value="link" class="form-control" readonly @focus="($event.target as HTMLInputElement).select()" />
      <button type="button" class="btn btn-primary" @click="copiar">
        <i class="mdi" :class="copiado ? 'mdi-check' : 'mdi-content-copy'"></i> {{ copiado ? 'Copiado' : 'Copiar' }}
      </button>
    </div>
    <small class="text-muted d-block mt-2">
      Válido até {{ dataHora(expira) }}. Gerar um novo link invalida o anterior.
    </small>
    <template #rodape>
      <a v-if="email" class="btn btn-secondary" :href="mailto"><i class="mdi mdi-email-outline"></i> Enviar por e-mail</a>
      <button class="btn btn-primary" @click="emit('fechar')">Concluir</button>
    </template>
  </ModalJanela>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import ModalJanela from '@/components/ModalJanela.vue'
import { dataHora } from '@/utils/formatos'

const props = defineProps<{ link: string | null; nome: string; email?: string; expira: string | null }>()
const emit = defineEmits<{ fechar: [] }>()
const copiado = ref(false)

watch(
  () => props.link,
  () => (copiado.value = false),
)

const mailto = computed(() => {
  const assunto = encodeURIComponent('BiblioTech - Defina sua senha')
  const corpo = encodeURIComponent(`Olá, ${props.nome}.\n\nAcesse o link abaixo para definir sua senha do BiblioTech:\n${props.link}\n`)
  return `mailto:${props.email}?subject=${assunto}&body=${corpo}`
})

async function copiar() {
  try {
    await navigator.clipboard.writeText(props.link ?? '')
  } catch {
    // Sem permissão de área de transferência (ex.: http): seleciona para copiar manualmente
    const campo = document.querySelector<HTMLInputElement>('.link-caixa input')
    campo?.select()
    document.execCommand('copy')
  }
  copiado.value = true
}
</script>

<style scoped>
.link-caixa {
  display: flex;
  gap: 0.5rem;
}
.link-caixa .form-control {
  font-size: 0.8rem;
}
.link-caixa .btn {
  white-space: nowrap;
}
</style>
