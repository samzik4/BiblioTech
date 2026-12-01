<template>
  <div class="row">
    <div class="form-group col-md-3">
      <label>Tipo <span class="obrigatorio">*</span></label>
      <CampoSelect
        v-model="modelo.tipoPessoa"
        :opcoes="[
          { valor: 'PF', rotulo: 'Pessoa Física' },
          { valor: 'PJ', rotulo: 'Pessoa Jurídica' },
        ]"
        required
        @change="modelo.cpfCnpj = ''"
      />
    </div>
    <div class="form-group col-md-3">
      <label>{{ modelo.tipoPessoa === 'PJ' ? 'CNPJ' : 'CPF' }} <span class="obrigatorio">*</span></label>
      <input
        v-model="modelo.cpfCnpj"
        v-mascara="modelo.tipoPessoa === 'PJ' ? 'cnpj' : 'cpf'"
        class="form-control"
        :placeholder="modelo.tipoPessoa === 'PJ' ? '00.000.000/0000-00' : '000.000.000-00'"
        required
      />
    </div>
    <div class="form-group col-md-6">
      <label>{{ modelo.tipoPessoa === 'PJ' ? 'Razão social / Nome' : 'Nome' }} <span class="obrigatorio">*</span></label>
      <input v-model="modelo.nome" class="form-control" maxlength="150" required />
    </div>
    <div class="form-group col-md-6">
      <label>Telefone <span v-if="contatoObrigatorio" class="obrigatorio">*</span></label>
      <input v-model="modelo.telefone" v-mascara="'telefone'" class="form-control" placeholder="(69) 99999-9999" :required="contatoObrigatorio" />
    </div>
    <div class="form-group col-md-6">
      <label>E-mail <span v-if="contatoObrigatorio" class="obrigatorio">*</span></label>
      <input v-model="modelo.email" type="email" class="form-control" maxlength="150" :required="contatoObrigatorio" />
    </div>
  </div>
</template>

<script setup lang="ts">
import CampoSelect from '@/components/CampoSelect.vue'
export interface PessoaForm {
  tipoPessoa: 'PF' | 'PJ'
  cpfCnpj: string
  nome: string
  telefone: string
  email: string
}

defineProps<{ contatoObrigatorio: boolean }>()
const modelo = defineModel<PessoaForm>({ required: true })
</script>
