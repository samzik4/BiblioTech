import type { Directive } from 'vue'

export const digitos = (v: string | null | undefined) => (v ?? '').replace(/\D/g, '')

export function data(v: string | null | undefined): string {
  if (!v) return '-'
  const [a, m, d] = v.substring(0, 10).split('-')
  return `${d}/${m}/${a}`
}

export function dataHora(v: string | null | undefined): string {
  if (!v) return '-'
  return new Date(v).toLocaleString('pt-BR', { dateStyle: 'short', timeStyle: 'short' })
}

export function moeda(v: number | null | undefined): string {
  return v == null ? '-' : v.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' })
}

export function hoje(): string {
  const d = new Date()
  return new Date(d.getTime() - d.getTimezoneOffset() * 60000).toISOString().substring(0, 10)
}

export function somarDias(base: string, dias: number): string {
  const d = new Date(`${base}T12:00:00`)
  d.setDate(d.getDate() + dias)
  return d.toISOString().substring(0, 10)
}

function aplicar(valor: string, padrao: string): string {
  const n = digitos(valor)
  let r = ''
  let i = 0
  for (const c of padrao) {
    if (i >= n.length) break
    r += c === '#' ? n[i++] : c
  }
  return r
}

export const cpf = (v: string | null | undefined) => aplicar(v ?? '', '###.###.###-##')
export const cnpj = (v: string | null | undefined) => aplicar(v ?? '', '##.###.###/####-##')
export const documento = (v: string | null | undefined) => (digitos(v).length > 11 ? cnpj(v) : cpf(v))
export const telefone = (v: string | null | undefined) =>
  digitos(v).length > 10 ? aplicar(v ?? '', '(##) #####-####') : aplicar(v ?? '', '(##) ####-####')

const mascaras: Record<string, (v: string) => string> = { cpf, cnpj, documento, telefone }

export const vMascara: Directive<HTMLInputElement, string> = {
  mounted(el, binding) {
    el.addEventListener('input', () => {
      const formatado = mascaras[binding.value]?.(el.value) ?? el.value
      if (formatado !== el.value) {
        el.value = formatado
        el.dispatchEvent(new Event('input'))
      }
    })
  },
}
