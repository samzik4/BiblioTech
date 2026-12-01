import { reactive } from 'vue'
import type { Funcionario } from '@/types'

const CHAVE = 'bibliotech.sessao'

interface Sessao {
  token: string | null
  expira: string | null
  funcionario: Funcionario | null
}

const salva = JSON.parse(localStorage.getItem(CHAVE) ?? 'null') as Sessao | null

export const sessao = reactive<Sessao>(salva ?? { token: null, expira: null, funcionario: null })

export function autenticado(): boolean {
  return !!sessao.token && !!sessao.expira && new Date(sessao.expira) > new Date()
}

export function entrar(token: string, expira: string, funcionario: Funcionario) {
  Object.assign(sessao, { token, expira, funcionario })
  localStorage.setItem(CHAVE, JSON.stringify(sessao))
}

export function sair() {
  Object.assign(sessao, { token: null, expira: null, funcionario: null })
  localStorage.removeItem(CHAVE)
}
