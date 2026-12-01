<template>
  <div v-if="aquisicao">
    <CabecalhoPagina :titulo="`Aquisição #${aquisicao.id}`" :subtitulo="`Registrada por ${aquisicao.funcionario}`">
      <button class="btn btn-secondary" @click="router.push('/aquisicoes')"><i class="mdi mdi-arrow-left"></i> Voltar</button>
      <RouterLink :to="`/aquisicoes/${aquisicao.id}/editar`" class="btn btn-primary"><i class="mdi mdi-pencil"></i> Editar</RouterLink>
    </CabecalhoPagina>

    <div class="card mb-4">
      <div class="card-body">
        <div class="info-grade">
          <div class="info">
            <span class="info-rotulo">Tipo</span>
            <span class="tipo-selo" :class="aquisicao.tipo === 'Compra' ? 'compra' : 'doacao'">
              <i class="mdi" :class="aquisicao.tipo === 'Compra' ? 'mdi-cart-outline' : 'mdi-gift-outline'"></i>
              {{ aquisicao.tipo === 'Compra' ? 'Compra' : 'Doação' }}
            </span>
          </div>
          <div class="info">
            <span class="info-rotulo">Data</span>
            <span>{{ data(aquisicao.data) }}</span>
          </div>
          <div class="info">
            <span class="info-rotulo">{{ aquisicao.tipo === 'Compra' ? 'Fornecedor' : 'Doador' }}</span>
            <span>{{ aquisicao.fornecedor ?? aquisicao.doador }}</span>
          </div>
          <div class="info">
            <span class="info-rotulo">{{ (aquisicao.origemDocumento ?? '').length > 11 ? 'CNPJ' : 'CPF' }}</span>
            <span>{{ documento(aquisicao.origemDocumento) }}</span>
          </div>
          <div class="info">
            <span class="info-rotulo">Telefone</span>
            <span>{{ aquisicao.origemTelefone ? telefone(aquisicao.origemTelefone) : '-' }}</span>
          </div>
          <template v-if="aquisicao.tipo === 'Compra'">
            <div class="info"><span class="info-rotulo">Modalidade</span><span>{{ aquisicao.modalidadeCompra }}</span></div>
            <div class="info"><span class="info-rotulo">Nº processo</span><span>{{ aquisicao.numeroProcesso ?? '-' }}</span></div>
            <div class="info"><span class="info-rotulo">Valor</span><span>{{ moeda(aquisicao.valor) }}</span></div>
          </template>
        </div>
        <div v-if="aquisicao.observacao" class="observacao">
          <span class="info-rotulo">Observações</span>
          <p class="mb-0">{{ aquisicao.observacao }}</p>
        </div>

        <div class="progresso-geral">
          <div class="d-flex justify-content-between mb-1">
            <span class="info-rotulo">Exemplares lançados</span>
            <strong>{{ totalLancados }} de {{ totalExemplares }}</strong>
          </div>
          <div class="barra"><div class="barra-preenchida" :style="{ width: `${percentual}%` }"></div></div>
        </div>
      </div>
    </div>

    <div v-if="pendentes.length" class="card mb-4">
      <div class="card-body">
        <div class="d-flex justify-content-between align-items-start flex-wrap mb-3 cabecalho-lancar">
          <div>
            <h4 class="secao-titulo">Lançar exemplares</h4>
            <p class="text-muted mb-0 dica">Escolha onde cada exemplar vai ficar. O código é gerado automaticamente.</p>
          </div>
          <span class="pendentes-selo">{{ lancamentos.length }} pendente{{ lancamentos.length === 1 ? '' : 's' }}</span>
        </div>

        <div v-if="lancamentos.length > 1" class="aplicar-todos">
          <span>Aplicar a todos:</span>
          <CampoSelect
            v-model="localizacaoGeral"
            :opcoes="localizacoes.map((l) => ({ valor: l.id, rotulo: rotuloLocal(l) }))"
            placeholder="Selecione a localização..."
            @change="aplicarTodos"
          />
        </div>

        <div class="lancamentos">
          <div v-for="(l, i) in lancamentos" :key="i" class="lancamento">
            <div class="lancamento-livro">
              <i class="mdi mdi-book-open-page-variant"></i>
              <div>
                <strong>{{ l.livro }}</strong>
                <small class="d-block text-muted">Exemplar {{ l.ordem }} de {{ l.total }}</small>
              </div>
            </div>
            <CampoSelect
              v-model="l.localizacaoId"
              :opcoes="[{ valor: null, rotulo: 'Não lançar agora' }, ...localizacoes.map((loc) => ({ valor: loc.id, rotulo: rotuloLocal(loc) }))]"
            />
          </div>
        </div>

        <div class="d-flex justify-content-between align-items-center flex-wrap rodape-lancar">
          <RouterLink to="/localizacoes" class="link-novo"><i class="mdi mdi-plus"></i> Nova localização</RouterLink>
          <div class="d-flex botoes">
            <button class="btn btn-cancelar" :disabled="!selecionados" @click="montarLancamentos">Limpar</button>
            <button class="btn btn-primary" :disabled="enviando || !selecionados" @click="lancar">
              <i class="mdi mdi-check"></i> Lançar {{ selecionados || '' }} exemplar{{ selecionados === 1 ? '' : 'es' }}
            </button>
          </div>
        </div>
      </div>
    </div>

    <div class="card mb-4">
      <div class="card-body">
        <h4 class="secao-titulo">Livros</h4>
        <div class="table-responsive">
          <table class="table">
            <thead><tr><th>Livro</th><th>ISBN</th><th>Lançados</th></tr></thead>
            <tbody>
              <tr v-for="i in aquisicao.itens" :key="i.id">
                <td><RouterLink :to="`/livros/${i.livroId}`">{{ i.livro }}</RouterLink></td>
                <td>{{ i.isbn }}</td>
                <td class="col-progresso">
                  <div class="d-flex align-items-center">
                    <div class="barra barra-pequena"><div class="barra-preenchida" :style="{ width: `${(i.lancados / i.quantidade) * 100}%` }"></div></div>
                    <span :class="i.lancados < i.quantidade ? 'text-warning' : 'text-success'">{{ i.lancados }}/{{ i.quantidade }}</span>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h4 class="secao-titulo">Exemplares lançados</h4>
        <div v-if="aquisicao.exemplares.length" class="table-responsive">
          <table class="table">
            <thead><tr><th>Código</th><th>Livro</th><th>Localização</th><th>Situação</th></tr></thead>
            <tbody>
              <tr v-for="e in aquisicao.exemplares" :key="e.id">
                <td><strong>{{ e.codigo }}</strong></td>
                <td>{{ e.livro }}</td>
                <td>{{ e.localizacao }}</td>
                <td><SeloSituacao :valor="e.status" /></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-else class="vazio">Nenhum exemplar lançado ainda.</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import SeloSituacao from '@/components/SeloSituacao.vue'
import { api } from '@/services/api'
import { aviso, erro, sucesso } from '@/utils/alertas'
import { data, documento, moeda, telefone } from '@/utils/formatos'
import type { Aquisicao, Localizacao } from '@/types'

interface Lancamento {
  itemId: number
  livro: string
  ordem: number
  total: number
  localizacaoId: number | null
}

const route = useRoute()
const router = useRouter()
const aquisicao = ref<Aquisicao | null>(null)
const localizacoes = ref<Localizacao[]>([])
const lancamentos = ref<Lancamento[]>([])
const localizacaoGeral = ref<number | null>(null)
const enviando = ref(false)

const pendentes = computed(() => aquisicao.value?.itens.filter((i) => i.lancados < i.quantidade) ?? [])
const totalExemplares = computed(() => aquisicao.value?.itens.reduce((t, i) => t + i.quantidade, 0) ?? 0)
const totalLancados = computed(() => aquisicao.value?.itens.reduce((t, i) => t + i.lancados, 0) ?? 0)
const percentual = computed(() => (totalExemplares.value ? (totalLancados.value / totalExemplares.value) * 100 : 0))
const selecionados = computed(() => lancamentos.value.filter((l) => l.localizacaoId).length)
const rotuloLocal = (l: Localizacao) => `${l.setor} - Estante ${l.estante}, Prateleira ${l.prateleira}`

function montarLancamentos() {
  localizacaoGeral.value = null
  lancamentos.value = pendentes.value.flatMap((i) => {
    const restantes = i.quantidade - i.lancados
    return Array.from({ length: restantes }, (_, n) => ({ itemId: i.id, livro: i.livro, ordem: n + 1, total: restantes, localizacaoId: null }))
  })
}

function aplicarTodos() {
  lancamentos.value.forEach((l) => (l.localizacaoId = localizacaoGeral.value))
}

async function carregar() {
  try {
    aquisicao.value = (await api.get<Aquisicao>(`/aquisicoes/${route.params.id}`)).data
    montarLancamentos()
  } catch (e) {
    erro(e)
    router.push('/aquisicoes')
  }
}

async function lancar() {
  const itens = lancamentos.value.filter((l) => l.localizacaoId).map((l) => ({ itemId: l.itemId, localizacaoId: l.localizacaoId }))
  if (!itens.length) return aviso('Defina a localização de ao menos um exemplar')
  enviando.value = true
  try {
    aquisicao.value = (await api.post<Aquisicao>(`/aquisicoes/${route.params.id}/exemplares`, itens)).data
    montarLancamentos()
    sucesso(`${itens.length} exemplar(es) lançado(s)`)
  } catch (e) {
    erro(e, 'Não foi possível lançar')
  } finally {
    enviando.value = false
  }
}

onMounted(async () => {
  await carregar()
  localizacoes.value = (await api.get<Localizacao[]>('/localizacoes')).data
})
</script>

<style scoped>
.secao-titulo {
  font-size: 0.95rem;
  font-weight: 600;
  margin-bottom: 1rem;
}
.info-grade {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  gap: 1.25rem;
}
.info {
  display: flex;
  flex-direction: column;
  gap: 0.2rem;
  font-size: 0.9rem;
}
.info-rotulo {
  font-size: 0.75rem;
  text-transform: uppercase;
  letter-spacing: 0.03em;
  color: #6c7293;
}
.tipo-selo {
  display: inline-flex;
  align-items: center;
  gap: 0.3rem;
  width: fit-content;
  padding: 0.15rem 0.6rem;
  border-radius: 999px;
  font-size: 0.8rem;
}
.tipo-selo.compra {
  background: rgba(0, 144, 231, 0.14);
  color: #4fb3f6;
}
.tipo-selo.doacao {
  background: rgba(255, 171, 0, 0.14);
  color: #ffab00;
}
.observacao {
  margin-top: 1.25rem;
  font-size: 0.9rem;
}
.progresso-geral {
  margin-top: 1.5rem;
  padding-top: 1.25rem;
  border-top: 1px solid #2c2e33;
  font-size: 0.85rem;
}
.barra {
  height: 6px;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.08);
  overflow: hidden;
}
.barra-preenchida {
  height: 100%;
  border-radius: 999px;
  background: #00d25b;
  transition: width 0.3s ease;
}
.barra-pequena {
  width: 80px;
  margin-right: 0.6rem;
}
.col-progresso {
  width: 180px;
}
.cabecalho-lancar {
  gap: 0.75rem;
}
.cabecalho-lancar .secao-titulo {
  margin-bottom: 0.25rem;
}
.dica {
  font-size: 0.85rem;
}
.pendentes-selo {
  padding: 0.2rem 0.65rem;
  border-radius: 999px;
  background: rgba(255, 171, 0, 0.14);
  color: #ffab00;
  font-size: 0.78rem;
  white-space: nowrap;
}
.aplicar-todos {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 0.75rem;
  padding: 0.6rem 0.75rem;
  border-radius: 8px;
  background: rgba(0, 144, 231, 0.06);
  font-size: 0.85rem;
  color: #a1a6c0;
}
.aplicar-todos span {
  white-space: nowrap;
}
.aplicar-todos .form-control {
  max-width: 360px;
}
.lancamentos {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}
.lancamento {
  display: grid;
  grid-template-columns: 1fr minmax(220px, 360px);
  gap: 1rem;
  align-items: center;
  padding: 0.6rem 0.75rem;
  border-radius: 8px;
  background: rgba(255, 255, 255, 0.03);
}
.lancamento-livro {
  display: flex;
  align-items: center;
  gap: 0.65rem;
  font-size: 0.875rem;
}
.lancamento-livro > .mdi {
  font-size: 1.3rem;
  color: #6c7293;
}
.rodape-lancar {
  margin-top: 1.25rem;
  gap: 0.75rem;
}
.link-novo {
  font-size: 0.8rem;
  color: #4fb3f6;
  text-decoration: none;
}
.link-novo:hover {
  color: #fff;
}
@media (max-width: 767px) {
  .lancamento {
    grid-template-columns: 1fr;
  }
}
</style>
