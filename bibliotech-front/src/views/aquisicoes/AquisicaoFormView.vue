<template>
  <div>
    <CabecalhoPagina :titulo="id ? `Editar Aquisição #${id}` : 'Registrar Aquisição'" />
    <form @submit.prevent="salvar">
      <div class="card mb-4">
        <div class="card-body">
          <h4 class="secao-titulo">Dados da aquisição</h4>
          <div class="row">
            <div class="form-group col-md-6">
              <label>Tipo <span class="obrigatorio">*</span></label>
              <div class="tipo-opcoes">
                <button type="button" class="tipo-opcao" :class="{ ativo: form.tipo === 'Compra' }" @click="form.tipo = 'Compra'">
                  <i class="mdi mdi-cart-outline"></i> Compra
                </button>
                <button type="button" class="tipo-opcao" :class="{ ativo: form.tipo === 'Doacao' }" @click="form.tipo = 'Doacao'">
                  <i class="mdi mdi-gift-outline"></i> Doação
                </button>
              </div>
            </div>
            <div class="form-group col-md-6">
              <label>Data <span class="obrigatorio">*</span></label>
              <input v-model="form.data" type="date" class="form-control" :max="hoje()" required />
            </div>
          </div>

          <div v-if="form.tipo === 'Compra'" class="row">
            <div class="form-group col-md-6">
              <div class="label-acao">
                <label>Fornecedor <span class="obrigatorio">*</span></label>
                <RouterLink to="/fornecedores/novo" class="link-novo"><i class="mdi mdi-plus"></i> Novo fornecedor</RouterLink>
              </div>
              <CampoSelect
                v-model="form.fornecedorId"
                :opcoes="fornecedores.map((f) => ({ valor: f.id, rotulo: f.nome, detalhe: documento(f.cpfCnpj) }))"
                required
              />
            </div>
            <div class="form-group col-md-6">
              <label>Modalidade <span class="obrigatorio">*</span></label>
              <input v-model="form.modalidadeCompra" class="form-control" list="modalidades" maxlength="45" placeholder="Ex.: Pregão" required />
              <datalist id="modalidades">
                <option v-for="m in modalidades" :key="m" :value="m" />
              </datalist>
            </div>
            <div class="form-group col-md-6">
              <label>Nº do processo / licitação</label>
              <input v-model="form.numeroProcesso" class="form-control" maxlength="45" placeholder="Opcional" />
            </div>
            <div class="form-group col-md-6">
              <label>Valor (R$)</label>
              <input v-model.number="form.valor" type="number" min="0" step="0.01" class="form-control" placeholder="0,00" />
            </div>
          </div>

          <div v-else class="row">
            <div class="form-group col-md-12">
              <div class="label-acao">
                <label>Doador <span class="obrigatorio">*</span></label>
                <a href="#" class="link-novo" @click.prevent="novoDoador = true"><i class="mdi mdi-plus"></i> Novo doador</a>
              </div>
              <CampoSelect
                v-model="form.doadorId"
                :opcoes="doadores.map((d) => ({ valor: d.id, rotulo: d.nome, detalhe: documento(d.cpfCnpj) }))"
                required
              />
            </div>
          </div>

          <div class="form-group mb-0">
            <label>Observações</label>
            <textarea v-model="form.observacao" class="form-control" rows="2" maxlength="500" placeholder="Opcional"></textarea>
          </div>
        </div>
      </div>

      <div class="card mb-4">
        <div class="card-body">
          <div class="d-flex justify-content-between align-items-center">
            <h4 class="secao-titulo mb-0">Livros</h4>
            <span class="total-exemplares">{{ totalExemplares }} exemplar{{ totalExemplares === 1 ? '' : 'es' }}</span>
          </div>
          <div class="itens-cabecalho">
            <span>Livro <span class="obrigatorio">*</span></span>
            <span>Qtd. <span class="obrigatorio">*</span></span>
            <span></span>
          </div>
          <div v-for="(item, i) in form.itens" :key="i" class="item-linha">
            <CampoSelect
              v-model="item.livroId"
              :opcoes="livros.map((l) => ({ valor: l.id, rotulo: l.titulo, detalhe: `${l.autor} · ISBN ${l.isbn}` }))"
              placeholder="Selecione o livro..."
              required
            />
            <input v-model.number="item.quantidade" type="number" min="1" class="form-control" required />
            <button type="button" class="btn-acao perigo" :disabled="form.itens.length === 1" title="Remover" @click="form.itens.splice(i, 1)">
              <i class="mdi mdi-trash-can-outline"></i>
            </button>
          </div>
          <div class="itens-rodape">
            <button type="button" class="btn-adicionar" @click="form.itens.push({ livroId: null, quantidade: 1 })">
              <i class="mdi mdi-plus"></i> Adicionar livro
            </button>
            <RouterLink to="/livros/novo" class="link-novo">Livro não cadastrado? Cadastre aqui</RouterLink>
          </div>
        </div>
      </div>

      <div class="d-flex justify-content-end botoes">
        <button type="button" class="btn btn-cancelar" @click="router.back()">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="enviando">
          <i class="mdi mdi-check"></i> {{ id ? 'Salvar alterações' : 'Registrar aquisição' }}
        </button>
      </div>
    </form>

    <ModalJanela :aberto="novoDoador" titulo="Cadastrar Doador" tamanho="lg" @fechar="novoDoador = false">
      <form id="form-doador" @submit.prevent="salvarDoador">
        <VinculoAluno v-model="alunoDoadorId" @selecionado="preencherDoadorComAluno" />
        <PessoaCampos v-model="doador" :contato-obrigatorio="false" />
      </form>
      <template #rodape>
        <button class="btn btn-cancelar" @click="novoDoador = false">Cancelar</button>
        <button class="btn btn-primary" type="submit" form="form-doador">Salvar</button>
      </template>
    </ModalJanela>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import ModalJanela from '@/components/ModalJanela.vue'
import PessoaCampos, { type PessoaForm } from '@/components/PessoaCampos.vue'
import VinculoAluno from '@/components/VinculoAluno.vue'
import { api } from '@/services/api'
import { erro, sucesso } from '@/utils/alertas'
import { documento, hoje, telefone } from '@/utils/formatos'
import type { Aquisicao, Doador, Fornecedor, Livro, Usuario } from '@/types'

const route = useRoute()
const router = useRouter()
const id = route.params.id as string | undefined
const modalidades = ['Pregão', 'Dispensa de licitação', 'Inexigibilidade', 'Concorrência', 'Tomada de preços', 'Convite', 'Compra direta']
const livros = ref<Livro[]>([])
const fornecedores = ref<Fornecedor[]>([])
const doadores = ref<Doador[]>([])
const novoDoador = ref(false)
const doador = ref<PessoaForm>({ tipoPessoa: 'PF', cpfCnpj: '', nome: '', telefone: '', email: '' })
const alunoDoadorId = ref<number | null>(null)
const enviando = ref(false)
const form = reactive({
  tipo: 'Compra' as 'Compra' | 'Doacao',
  data: hoje(),
  fornecedorId: null as number | null,
  modalidadeCompra: '',
  numeroProcesso: '',
  valor: null as number | null,
  doadorId: null as number | null,
  observacao: '',
  itens: [{ livroId: null as number | null, quantidade: 1 }],
})
const totalExemplares = computed(() => form.itens.reduce((t, i) => t + (Number(i.quantidade) || 0), 0))

onMounted(async () => {
  try {
    const [l, f, d] = await Promise.all([api.get<Livro[]>('/livros'), api.get<Fornecedor[]>('/fornecedores'), api.get<Doador[]>('/doadores')])
    livros.value = l.data
    fornecedores.value = f.data
    doadores.value = d.data
    if (id) {
      const { data } = await api.get<Aquisicao>(`/aquisicoes/${id}`)
      Object.assign(form, {
        tipo: data.tipo,
        data: data.data,
        fornecedorId: data.fornecedorId,
        modalidadeCompra: data.modalidadeCompra ?? '',
        numeroProcesso: data.numeroProcesso ?? '',
        valor: data.valor,
        doadorId: data.doadorId,
        observacao: data.observacao ?? '',
        itens: data.itens.map((i) => ({ livroId: i.livroId, quantidade: i.quantidade })),
      })
    }
  } catch (e) {
    erro(e)
    router.push('/aquisicoes')
  }
})

function preencherDoadorComAluno(aluno: Usuario | null) {
  if (!aluno) return
  doador.value = { ...doador.value, tipoPessoa: 'PF', nome: aluno.nome, telefone: telefone(aluno.telefone), email: aluno.email }
}

async function salvarDoador() {
  try {
    const { data } = await api.post<Doador>('/doadores', { ...doador.value, usuarioId: alunoDoadorId.value })
    doadores.value = [...doadores.value, data].sort((x, y) => x.nome.localeCompare(y.nome))
    form.doadorId = data.id
    novoDoador.value = false
    doador.value = { tipoPessoa: 'PF', cpfCnpj: '', nome: '', telefone: '', email: '' }
    alunoDoadorId.value = null
    sucesso('Doador cadastrado e selecionado')
  } catch (e) {
    erro(e, 'Não foi possível cadastrar o doador')
  }
}

async function salvar() {
  enviando.value = true
  try {
    const corpo = { ...form, valor: form.valor === null || (form.valor as unknown) === '' ? null : form.valor }
    const { data } = id ? await api.put<Aquisicao>(`/aquisicoes/${id}`, corpo) : await api.post<Aquisicao>('/aquisicoes', corpo)
    sucesso(id ? 'Aquisição atualizada' : 'Aquisição registrada')
    router.push(`/aquisicoes/${data.id}`)
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  } finally {
    enviando.value = false
  }
}
</script>

<style scoped>
.secao-titulo {
  font-size: 0.95rem;
  font-weight: 600;
  margin-bottom: 1.25rem;
}
.tipo-opcoes {
  display: flex;
  gap: 0.5rem;
}
.tipo-opcao {
  flex: 1;
  height: 40px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.4rem;
  border: 1px solid #2c2e33;
  border-radius: 8px;
  background: transparent;
  color: #6c7293;
  font-size: 0.875rem;
  cursor: pointer;
  transition: all 0.15s ease;
}
.tipo-opcao i {
  font-size: 1.1rem;
}
.tipo-opcao:hover {
  color: #fff;
  border-color: #6c7293;
}
.tipo-opcao.ativo {
  background: rgba(0, 144, 231, 0.14);
  border-color: #0090e7;
  color: #4fb3f6;
}
.label-acao {
  display: flex;
  justify-content: space-between;
  align-items: baseline;
}
.link-novo {
  font-size: 0.8rem;
  color: #4fb3f6;
  text-decoration: none;
}
.link-novo:hover {
  color: #fff;
}
.total-exemplares {
  padding: 0.2rem 0.6rem;
  border-radius: 999px;
  background: rgba(0, 144, 231, 0.14);
  color: #4fb3f6;
  font-size: 0.78rem;
}
.itens-cabecalho,
.item-linha {
  display: grid;
  grid-template-columns: 1fr 110px 32px;
  gap: 0.75rem;
  align-items: center;
}
.itens-cabecalho {
  margin: 1.25rem 0 0.4rem;
  font-size: 0.8rem;
  color: #6c7293;
}
.item-linha {
  margin-bottom: 0.5rem;
}
.item-linha .btn-acao:disabled {
  opacity: 0.3;
  cursor: default;
}
.itens-rodape {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 0.75rem;
}
.btn-adicionar {
  display: inline-flex;
  align-items: center;
  gap: 0.3rem;
  height: 34px;
  padding: 0 0.85rem;
  border: 1px dashed #2c2e33;
  border-radius: 8px;
  background: transparent;
  color: #4fb3f6;
  font-size: 0.85rem;
  cursor: pointer;
}
.btn-adicionar:hover {
  border-color: #0090e7;
  background: rgba(0, 144, 231, 0.08);
}
</style>
