import axios from 'axios'
import router from '@/router'
import { sair, sessao } from './sessao'

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? '/api',
})

api.interceptors.request.use((config) => {
  if (sessao.token) config.headers.Authorization = `Bearer ${sessao.token}`
  return config
})

api.interceptors.response.use(
  (resposta) => resposta,
  (erro) => {
    if (erro.response?.status === 401 && sessao.token) {
      sair()
      router.push({ name: 'login', query: { expirou: '1' } })
    }
    return Promise.reject(erro)
  },
)
