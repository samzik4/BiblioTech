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
              <tr><th>Nome</th><th>CPF</th><th>E-mail</th><th>Telefone</th><th class="col-num">Admissão</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="f in visiveis" :key="f.id">
                <td>
                  {{ f.nome }}
                  <span v-if="f.id === sessao.funcionario?.id" class="badge badge-outline-info ml-1">você</span>
                </td>
                <td>{{ cpf(f.cpf) }}</td>
                <td>{{ f.email }}</td>
                <td>{{ telefone(f.telefone) }}</td>
                <td class="col-num">{{ data(f.dataAdmissao) }}</td>
                <td class="col-acoes">
                  <BotoesAcao
                    :ver="false"
                    :excluir="f.id !== sessao.funcionario?.id"
                    @editar="router.push(`/funcionarios/${f.id}/editar`)"
                    @excluir="excluir(f)"
                  />
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">Nenhum funcionário encontrado.</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import { api } from '@/services/api'
import { sessao } from '@/services/sessao'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { cpf, data, telefone } from '@/utils/formatos'
import { usePaginacao } from '@/utils/paginacao'
import type { Funcionario } from '@/types'

const router = useRouter()
const funcionarios = ref<Funcionario[]>([])
const busca = ref('')
const carregando = ref(true)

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

async function excluir(f: Funcionario) {
  if (!(await confirmar('Excluir funcionário?', `Deseja excluir "${f.nome}"? Ele perderá o acesso ao sistema.`, 'Excluir', true))) return
  try {
    await api.delete(`/funcionarios/${f.id}`)
    funcionarios.value = funcionarios.value.filter((x) => x.id !== f.id)
    sucesso('Funcionário excluído')
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}

onMounted(carregar)
</script>
