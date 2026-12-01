<template>
  <span class="selo" :class="cor">{{ rotulo }}</span>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{ valor: string }>()

type Cor = 'azul' | 'verde' | 'vermelho' | 'amarelo' | 'cinza'

const cores: Record<string, Cor> = {
  Ativo: 'azul',
  Vencido: 'vermelho',
  Devolvido: 'verde',
  Disponível: 'verde',
  Emprestado: 'azul',
  Perdido: 'vermelho',
  Danificado: 'amarelo',
  Descartado: 'cinza',
  Compra: 'azul',
  Doacao: 'amarelo',
}

const cor = computed(() => cores[props.valor] ?? 'cinza')
const rotulo = computed(() => (props.valor === 'Doacao' ? 'Doação' : props.valor === 'Ativo' ? 'Em dia' : props.valor))
</script>

<style scoped>
.selo {
  display: inline-block;
  padding: 0.15rem 0.55rem;
  border-radius: 999px;
  font-size: 0.75rem;
  font-weight: 500;
  line-height: 1.4;
  white-space: nowrap;
}
.azul {
  background: rgba(0, 144, 231, 0.14);
  color: #4fb3f6;
}
.verde {
  background: rgba(0, 210, 91, 0.14);
  color: #00d25b;
}
.vermelho {
  background: rgba(252, 66, 74, 0.14);
  color: #fc424a;
}
.amarelo {
  background: rgba(255, 171, 0, 0.14);
  color: #ffab00;
}
.cinza {
  background: rgba(255, 255, 255, 0.08);
  color: #a1a6c0;
}
</style>
