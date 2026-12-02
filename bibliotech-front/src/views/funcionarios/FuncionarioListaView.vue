<template>
  <div>
    <CabecalhoPagina titulo="Funcionários" subtitulo="Pessoas com acesso ao sistema">
      <RouterLink to="/funcionarios/novo" class="btn btn-primary"><i class="mdi mdi-plus"></i> Cadastrar Funcionário</RouterLink>
    </CabecalhoPagina>

    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por nome, CPF ou e-mail" />
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Nome</th><th>CPF</th><th>E-mail</th><th>Telefone</th><th class="col-num">Admissão</th><th class="col-num">Situação</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="f in visiveis" :key="f.id" :class="{ inativo: !f.ativo }">
                <td>
                  {{ f.nome }}
                  <span v-if="f.id === sessao.funcionario?.id" class="badge badge-outline-info ml-1">você</span>
                </td>
                <td>{{ cpf(f.cpf) }}</td>
                <td>{{ f.email }}</td>
                <td>{{ telefone(f.telefone) }}</td>
                <td class="col-num">{{ data(f.dataAdmissao) }}</td>
                <td class="col-num"><span class="selo-situacao" :class="f.ativo ? 'ativo' : 'inativo'">{{ f.ativo ? 'Ativo' : 'Inativo' }}</span></td>
                <td class="col-acoes">
                  <BotoesAcao :ver="false" :excluir="false" @editar="router.push(`/funcionarios/${f.id}/editar`)">
                    <button v-if="f.ativo" type="button" class="btn-acao aviso" title="Gerar link para definir senha" @click="abrirLink(f)">
                      <i class="mdi mdi-key-variant"></i>
                    </button>
                    <button
                      v-if="f.id !== sessao.funcionario?.id"
                      type="button"
                      class="btn-acao"
                      :class="f.ativo ? 'perigo' : 'sucesso'"
                      :title="f.ativo ? 'Inativar acesso' : 'Reativar acesso'"
                      @click="alterarSituacao(f)"
                    >
                      <i class="mdi" :class="f.ativo ? 'mdi-account-off-outline' : 'mdi-account-check-outline'"></i>
                    </button>
                  </BotoesAcao>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">Nenhum funcionário encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>

    <LinkSenhaModal :link="link?.link ?? null" :expira="link?.expira ?? null" :nome="link?.nome ?? ''" :email="link?.email" @fechar="link = null" />
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import LinkSenhaModal from '@/components/LinkSenhaModal.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import { api } from '@/services/api'
import { sessao } from '@/services/sessao'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { cpf, data, telefone } from '@/utils/formatos'
import { gerarLinkSenha, type LinkSenha } from '@/utils/linkSenha'
import { usePaginacao } from '@/utils/paginacao'
import type { Funcionario } from '@/types'

const router = useRouter()
const funcionarios = ref<Funcionario[]>([])
const busca = ref('')
const carregando = ref(true)
const link = ref<(LinkSenha & { nome: string; email: string }) | null>(null)

async function abrirLink(f: Funcionario) {
  try {
    link.value = { ...(await gerarLinkSenha(f.id)), nome: f.nome, email: f.email }
  } catch (e) {
    erro(e, 'Não foi possível gerar o link')
  }
}

const filtrados = computed(() => {
  const t = busca.value.toLowerCase()
  const d = t.replace(/\D/g, '')
  return funcionarios.value.filter(
    (f) => !t || f.nome.toLowerCase().includes(t) || f.email.toLowerCase().includes(t) || (d !== '' && f.cpf.includes(d)),
  )
})
const { pagina, totalPaginas, visiveis } = usePaginacao(filtrados)

async function carregar() {
  try {
    funcionarios.value = (await api.get<Funcionario[]>('/funcionarios')).data
  } catch (e) {
    erro(e, 'Erro ao carregar funcionários')
  } finally {
    carregando.value = false
  }
}

/** Funcionário não é excluído: o acesso é inativado (e pode ser reativado). */
async function alterarSituacao(f: Funcionario) {
  const inativar = f.ativo
  const ok = inativar
    ? await confirmar('Inativar acesso?', `${f.nome} não conseguirá mais entrar no sistema. Os registros dele continuam no histórico.`, 'Inativar', true)
    : await confirmar('Reativar acesso?', `${f.nome} voltará a entrar no sistema com a senha atual.`, 'Reativar')
  if (!ok) return
  try {
    const { data } = await api.patch<Funcionario>(`/funcionarios/${f.id}/situacao`, { ativo: !inativar })
    Object.assign(f, data)
    sucesso(inativar ? 'Acesso inativado' : 'Acesso reativado')
  } catch (e) {
    erro(e, 'Não foi possível alterar a situação')
  }
}

onMounted(carregar)
</script>

<style scoped>
.inativo td:not(.col-acoes) {
  opacity: 0.5;
}
.selo-situacao {
  display: inline-block;
  padding: 0.15rem 0.55rem;
  border-radius: 999px;
  font-size: 0.75rem;
  font-weight: 500;
}
.selo-situacao.ativo {
  background: rgba(0, 210, 91, 0.14);
  color: #00d25b;
}
.selo-situacao.inativo {
  background: rgba(255, 255, 255, 0.08);
  color: #a1a6c0;
}
</style>
