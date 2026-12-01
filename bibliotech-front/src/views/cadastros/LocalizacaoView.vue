<template>
  <div>
    <CabecalhoPagina titulo="Localizações" subtitulo="Setores, estantes e prateleiras onde os exemplares ficam">
      <button class="btn btn-primary" @click="abrir()"><i class="mdi mdi-plus"></i> Cadastrar Localização</button>
    </CabecalhoPagina>
    <div class="card">
      <div class="card-body">
        <FiltroBusca v-model="busca" placeholder="Pesquisar por setor" />
        <div class="table-responsive">
          <table class="table">
            <thead>
              <tr><th>Setor</th><th class="col-num">Estante</th><th class="col-num">Prateleira</th><th class="col-num">Exemplares</th><th class="col-acoes text-right">Ações</th></tr>
            </thead>
            <tbody>
              <tr v-for="l in visiveis" :key="l.id">
                <td>{{ l.setor }}</td>
                <td class="col-num">{{ l.estante }}</td>
                <td class="col-num">{{ l.prateleira }}</td>
                <td class="col-num">{{ l.totalExemplares }}</td>
                <td class="col-acoes"><BotoesAcao :ver="false" @editar="abrir(l)" @excluir="excluir(l)" /></td>
              </tr>
            </tbody>
          </table>
        </div>
        <p v-if="!carregando && !filtrados.length" class="vazio">{{ busca ? 'Nenhuma localização encontrada.' : 'Nenhuma localização cadastrada.' }}</p>
        <PaginacaoLista v-model="pagina" :total="totalPaginas" />
      </div>
    </div>

    <ModalJanela :aberto="aberto" :titulo="form.id ? 'Editar Localização' : 'Cadastrar Localização'" @fechar="aberto = false">
      <form id="form-localizacao" @submit.prevent="salvar">
        <div class="form-group">
          <label>Setor <span class="obrigatorio">*</span></label>
          <input v-model="form.setor" class="form-control" maxlength="45" required />
        </div>
        <div class="row">
          <div class="form-group col-6 mb-0">
            <label>Estante <span class="obrigatorio">*</span></label>
            <input v-model.number="form.estante" type="number" min="1" class="form-control" required />
          </div>
          <div class="form-group col-6 mb-0">
            <label>Prateleira <span class="obrigatorio">*</span></label>
            <input v-model.number="form.prateleira" type="number" min="1" class="form-control" required />
          </div>
        </div>
      </form>
      <template #rodape>
        <button class="btn btn-cancelar" @click="aberto = false">Cancelar</button>
        <button class="btn btn-primary" type="submit" form="form-localizacao">Salvar</button>
      </template>
    </ModalJanela>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import BotoesAcao from '@/components/BotoesAcao.vue'
import CabecalhoPagina from '@/components/CabecalhoPagina.vue'
import ModalJanela from '@/components/ModalJanela.vue'
import FiltroBusca from '@/components/FiltroBusca.vue'
import PaginacaoLista from '@/components/PaginacaoLista.vue'
import { api } from '@/services/api'
import { confirmar, erro, sucesso } from '@/utils/alertas'
import { usePaginacao } from '@/utils/paginacao'
import type { Localizacao } from '@/types'

const itens = ref<Localizacao[]>([])
const carregando = ref(true)
const aberto = ref(false)
const form = reactive({ id: 0, setor: '', estante: 1, prateleira: 1 })
const busca = ref('')
const filtrados = computed(() => {
  const t = busca.value.toLowerCase()
  return t ? itens.value.filter((l) => l.setor.toLowerCase().includes(t)) : itens.value
})
const { pagina, totalPaginas, visiveis } = usePaginacao(filtrados)

async function carregar() {
  try {
    itens.value = (await api.get<Localizacao[]>('/localizacoes')).data
  } catch (e) {
    erro(e)
  } finally {
    carregando.value = false
  }
}

function abrir(l?: Localizacao) {
  Object.assign(form, { id: l?.id ?? 0, setor: l?.setor ?? '', estante: l?.estante ?? 1, prateleira: l?.prateleira ?? 1 })
  aberto.value = true
}

async function salvar() {
  try {
    if (form.id) await api.put(`/localizacoes/${form.id}`, form)
    else await api.post('/localizacoes', form)
    sucesso(form.id ? 'Localização atualizada' : 'Localização cadastrada')
    aberto.value = false
    await carregar()
  } catch (e) {
    erro(e, 'Não foi possível salvar')
  }
}

async function excluir(l: Localizacao) {
  if (!(await confirmar('Excluir localização?', `Deseja excluir ${l.setor} - Estante ${l.estante}, Prateleira ${l.prateleira}?`, 'Excluir', true))) return
  try {
    await api.delete(`/localizacoes/${l.id}`)
    sucesso('Localização excluída')
    await carregar()
  } catch (e) {
    erro(e, 'Não foi possível excluir')
  }
}

onMounted(carregar)
</script>
