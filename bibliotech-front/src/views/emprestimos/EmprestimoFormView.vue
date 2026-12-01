<template>
  <div>
    <CabecalhoPagina titulo="Registrar Empréstimo" subtitulo="Um exemplar por empréstimo; máximo de 3 empréstimos ativos por aluno" />
    <div class="row">
      <div class="col-lg-6 grid-margin stretch-card">
        <div class="card">
          <div class="card-body">
            <h4 class="card-title">1. Aluno</h4>
            <div v-if="usuario" class="selecionado">
              <div class="selecionado-topo">
                <div>
                  <strong>{{ usuario.nome }}</strong>
                  <small class="d-block text-muted">Matrícula {{ usuario.matricula }} · {{ telefone(usuario.telefone) }}</small>
                </div>
                <button type="button" class="link-trocar" @click="usuario = null">Trocar</button>
              </div>
              <p class="mb-0 mt-2">
                Empréstimos ativos:
                <strong :class="usuario.emprestimosAtivos >= 3 ? 'text-danger' : ''">{{ usuario.emprestimosAtivos }} de 3</strong>
              </p>
              <div v-if="usuario.emprestimosAtrasados" class="alert alert-danger mt-2 mb-0">
                {{ usuario.emprestimosAtrasados }} empréstimo(s) em atraso. Registre a devolução antes de emprestar.
              </div>
              <div v-else-if="usuario.penalidadeAtiva" class="alert alert-danger mt-2 mb-0">Penalidade ativa até {{ data(usuario.penalidadeAte) }}.</div>
              <div v-else-if="usuario.emprestimosAtivos >= 3" class="alert alert-danger mt-2 mb-0">Limite de empréstimos atingido.</div>
            </div>
            <template v-else>
              <FiltroBusca v-model="buscaAluno" placeholder="Digite nome ou matrícula" />
              <div v-if="alunos.length" class="lista">
                <button v-for="a in alunos" :key="a.id" type="button" class="lista-item" @click="usuario = a">
                  <strong>{{ a.nome }}</strong>
                  <small class="text-muted">Matrícula {{ a.matricula }}</small>
                </button>
              </div>
              <p v-else-if="buscaAluno" class="text-muted mb-0">Nenhum aluno encontrado.</p>
            </template>
          </div>
        </div>
      </div>
      <div class="col-lg-6 grid-margin stretch-card">
        <div class="card">
          <div class="card-body">
            <h4 class="card-title">2. Livro</h4>
            <div v-if="livro" class="selecionado">
              <div class="selecionado-topo">
                <div>
                  <strong>{{ livro.titulo }}</strong>
                  <small class="d-block text-muted">{{ livro.autor }} · ISBN {{ livro.isbn }}</small>
                </div>
                <button type="button" class="link-trocar" @click="trocarLivro">Trocar</button>
              </div>
              <p class="mb-0 mt-2">
                Disponíveis: <strong :class="livro.disponiveis ? 'text-success' : 'text-danger'">{{ livro.disponiveis }} de {{ livro.totalExemplares }}</strong>
              </p>
              <p v-if="exemplar" class="mb-0 mt-1 text-muted exemplar-info">
                Exemplar que sai: <strong class="text-white">{{ exemplar.codigo }}</strong> · {{ exemplar.localizacao }}
              </p>
            </div>
            <template v-else>
              <FiltroBusca v-model="buscaLivro" placeholder="Digite título, autor ou ISBN" />
              <div v-if="livros.length" class="lista">
                <button
                  v-for="l in livros"
                  :key="l.id"
                  type="button"
                  class="lista-item"
                  :disabled="!l.disponiveis"
                  @click="escolherLivro(l)"
                >
                  <div class="lista-linha">
                    <strong>{{ l.titulo }}</strong>
                    <span class="disponibilidade" :class="l.disponiveis ? 'livre' : 'esgotado'">{{ l.disponiveis }}/{{ l.totalExemplares }}</span>
                  </div>
                  <small class="text-muted">{{ l.autor }}{{ l.disponiveis ? '' : ' · nenhum exemplar disponível' }}</small>
                </button>
              </div>
              <p v-else-if="buscaLivro" class="text-muted mb-0">Nenhum livro encontrado.</p>
            </template>
          </div>
        </div>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h4 class="card-title">3. Confirmação</h4>
        <div class="row align-items-end">
          <div class="form-group col-md-4">
            <label>Data do empréstimo</label>
            <input class="form-control" :value="data(hoje())" readonly />
          </div>
          <div class="form-group col-md-4">
            <label>Devolução prevista <span class="obrigatorio">*</span></label>
            <input v-model="dataPrevista" type="date" class="form-control" :min="hoje()" required />
          </div>
          <div class="form-group col-md-4">
            <label>Exemplar selecionado</label>
            <input class="form-control" :value="exemplar ? `${exemplar.codigo} — ${exemplar.livro}` : ''" readonly />
          </div>
        </div>
        <div class="d-flex justify-content-end botoes">
          <button type="button" class="btn btn-cancelar" @click="router.back()">Cancelar</button>
          <button type="button" class="btn btn-primary" :disabled="!usuario || !exemplar || enviando || bloqueado" @click="salvar">Salvar</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import { api } from '@/services/api'
import { aviso, erro, sucesso } from '@/utils/alertas'
import { data, hoje, somarDias, telefone } from '@/utils/formatos'
import type { Emprestimo, Exemplar, Livro, Usuario } from '@/types'

const LIMITE_LISTA = 8

const router = useRouter()
const buscaAluno = ref('')
const alunos = ref<Usuario[]>([])
const usuario = ref<Usuario | null>(null)
const buscaLivro = ref('')
const livros = ref<Livro[]>([])
const livro = ref<Livro | null>(null)
const exemplar = ref<Exemplar | null>(null)
/** Aluno com atraso, penalidade ou no limite não pode pegar livro. */
const bloqueado = computed(
  () => !!usuario.value && (usuario.value.emprestimosAtrasados > 0 || usuario.value.penalidadeAtiva || usuario.value.emprestimosAtivos >= 3),
)
const dataPrevista = ref(somarDias(hoje(), 7))
const enviando = ref(false)

/** Busca parcial (nome ou matrícula) a partir de 3 caracteres, vinda do FiltroBusca. */
watch(buscaAluno, async (termo) => {
  if (!termo) {
    alunos.value = []
    return
  }
  try {
    alunos.value = (await api.get<Usuario[]>('/usuarios', { params: { busca: termo } })).data.slice(0, LIMITE_LISTA)
  } catch (e) {
    erro(e)
  }
})

/** Busca livros (título, autor ou ISBN) mostrando quantos exemplares estão livres. */
watch(buscaLivro, async (termo) => {
  if (!termo) {
    livros.value = []
    return
  }
  try {
    const lista = (await api.get<Livro[]>('/livros', { params: { busca: termo } })).data
    livros.value = lista.sort((a, b) => Number(!a.disponiveis) - Number(!b.disponiveis)).slice(0, LIMITE_LISTA)
  } catch (e) {
    erro(e)
  }
})

/** Ao escolher o livro, separa automaticamente o primeiro exemplar disponível. */
async function escolherLivro(l: Livro) {
  try {
    const disponiveis = (await api.get<Exemplar[]>('/exemplares', { params: { livroId: l.id, statusId: 1 } })).data
    if (!disponiveis.length) return aviso('Nenhum exemplar disponível deste livro')
    livro.value = l
    exemplar.value = disponiveis[0]
  } catch (e) {
    erro(e)
  }
}

function trocarLivro() {
  livro.value = null
  exemplar.value = null
}

async function salvar() {
  enviando.value = true
  try {
    const { data: r } = await api.post<Emprestimo>('/emprestimos', {
      usuarioId: usuario.value!.id,
      exemplarId: exemplar.value!.id,
      dataPrevista: dataPrevista.value,
    })
    sucesso(`Empréstimo registrado. Devolução até ${data(r.dataPrevista)}`)
    router.push('/emprestimos')
  } catch (e) {
    erro(e, 'Empréstimo não permitido')
  } finally {
    enviando.value = false
  }
}
</script>

<style scoped>
.lista {
  max-height: 205px;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
  gap: 4px;
}
.lista-item {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 2px;
  padding: 0.55rem 0.75rem;
  border: 1px solid transparent;
  border-radius: 8px;
  background: rgba(255, 255, 255, 0.03);
  color: #fff;
  text-align: left;
  font-size: 0.875rem;
  cursor: pointer;
  transition:
    background-color 0.15s ease,
    border-color 0.15s ease;
}
.lista-item:hover {
  background: rgba(255, 255, 255, 0.07);
}
.lista-item.ativo {
  border-color: #0090e7;
  background: rgba(0, 144, 231, 0.12);
}
.selecionado {
  padding: 0.75rem 0.9rem;
  border: 1px solid #0090e7;
  border-radius: 8px;
  background: rgba(0, 144, 231, 0.08);
}
.selecionado-topo {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 0.5rem;
}
.lista-item:disabled {
  opacity: 0.45;
  cursor: not-allowed;
}
.lista-linha {
  display: flex;
  justify-content: space-between;
  align-items: center;
  width: 100%;
  gap: 0.5rem;
}
.disponibilidade {
  padding: 0.1rem 0.5rem;
  border-radius: 999px;
  font-size: 0.75rem;
  white-space: nowrap;
}
.disponibilidade.livre {
  background: rgba(0, 210, 91, 0.14);
  color: #00d25b;
}
.disponibilidade.esgotado {
  background: rgba(252, 66, 74, 0.14);
  color: #fc424a;
}
.exemplar-info {
  font-size: 0.85rem;
}
.link-trocar {
  border: 0;
  background: transparent;
  color: #4fb3f6;
  font-size: 0.8rem;
  cursor: pointer;
}
.link-trocar:hover {
  color: #fff;
}
</style>
