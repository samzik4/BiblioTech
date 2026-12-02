import { api } from '@/services/api'

export interface LinkSenha {
  link: string
  expira: string
}

/** Gera o link para o funcionário definir a senha (usa o endereço atual do sistema). */
export async function gerarLinkSenha(funcionarioId: number): Promise<LinkSenha> {
  const { data } = await api.post<{ token: string; expira: string }>(`/funcionarios/${funcionarioId}/link-senha`)
  return { link: `${window.location.origin}/definir-senha?token=${data.token}`, expira: data.expira }
}
