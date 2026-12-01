import Swal from 'sweetalert2'
import { isAxiosError } from 'axios'

const tema = {
  background: '#191c24',
  color: '#ffffff',
}

/** Modal padrão do sistema: compacto, ícone pequeno e botões no estilo da aplicação. */
const modal = Swal.mixin({
  ...tema,
  width: 380,
  buttonsStyling: false,
  reverseButtons: true,
  customClass: classesModal(),
})

function classesModal(perigo = false) {
  return {
    popup: 'bt-modal',
    icon: 'bt-modal-icone',
    title: 'bt-modal-titulo',
    htmlContainer: 'bt-modal-texto',
    actions: 'bt-modal-acoes',
    confirmButton: `bt-modal-btn ${perigo ? 'bt-modal-perigo' : 'bt-modal-confirmar'}`,
    cancelButton: 'bt-modal-btn bt-modal-cancelar',
  }
}

/** Notificação rápida no canto: a cor vem do tipo (sucesso, info, aviso, erro) via CSS em app.css. */
const toast = Swal.mixin({
  toast: true,
  position: 'top-end',
  showConfirmButton: false,
  timer: 3500,
  timerProgressBar: true,
  customClass: { popup: 'bt-toast' },
})

export function mensagemErro(erro: unknown): string {
  if (isAxiosError(erro)) {
    if (!erro.response) return 'Não foi possível conectar ao servidor.'
    return erro.response.data?.mensagem ?? 'Erro inesperado. Tente novamente.'
  }
  return 'Erro inesperado. Tente novamente.'
}

export function sucesso(titulo: string) {
  return toast.fire({ icon: 'success', title: titulo })
}

export function info(titulo: string) {
  return toast.fire({ icon: 'info', title: titulo })
}

export function alerta(titulo: string) {
  return toast.fire({ icon: 'warning', title: titulo })
}

export function falha(titulo: string) {
  return toast.fire({ icon: 'error', title: titulo })
}

export function erro(e: unknown, titulo = 'Não foi possível concluir') {
  return modal.fire({ icon: 'error', title: titulo, text: mensagemErro(e) })
}

export function aviso(titulo: string, texto?: string) {
  return modal.fire({ icon: 'warning', title: titulo, text: texto })
}

/** Pergunta após salvar: "Cadastrar" continua no fluxo, "Voltar à lista" sai. */
export async function proximoPasso(titulo: string, texto: string, botao = 'Cadastrar'): Promise<boolean> {
  const r = await modal.fire({
    icon: 'success',
    title: titulo,
    text: texto,
    showCancelButton: true,
    confirmButtonText: botao,
    cancelButtonText: 'Voltar à lista',
    customClass: { ...classesModal(), cancelButton: 'bt-modal-btn bt-modal-neutro' },
  })
  return r.isConfirmed
}

/** Primeiras duas palavras de um título, para mensagens curtas. */
export function nomeCurto(titulo: string): string {
  const partes = titulo.trim().split(/\s+/)
  return partes.slice(0, 2).join(' ') + (partes.length > 2 ? '…' : '')
}

export async function confirmar(titulo: string, texto: string, botao = 'Confirmar', perigo = false): Promise<boolean> {
  const r = await modal.fire({
    icon: perigo ? 'warning' : 'question',
    title: titulo,
    text: texto,
    showCancelButton: true,
    confirmButtonText: botao,
    cancelButtonText: 'Cancelar',
    customClass: classesModal(perigo),
  })
  return r.isConfirmed
}
