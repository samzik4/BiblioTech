import { createRouter, createWebHistory } from 'vue-router'
import { autenticado } from '@/services/sessao'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/login', name: 'login', component: () => import('@/views/auth/LoginView.vue'), meta: { publica: true } },
    { path: '/definir-senha', component: () => import('@/views/auth/DefinirSenhaView.vue'), meta: { publica: true } },

    { path: '/', component: () => import('@/views/HomeView.vue') },

    { path: '/usuarios', component: () => import('@/views/usuarios/UsuarioListaView.vue') },
    { path: '/usuarios/novo', component: () => import('@/views/usuarios/UsuarioFormView.vue') },
    { path: '/usuarios/:id/editar', component: () => import('@/views/usuarios/UsuarioFormView.vue') },
    { path: '/funcionarios', component: () => import('@/views/funcionarios/FuncionarioListaView.vue') },
    { path: '/funcionarios/novo', component: () => import('@/views/funcionarios/FuncionarioFormView.vue') },
    { path: '/funcionarios/:id/editar', component: () => import('@/views/funcionarios/FuncionarioFormView.vue') },

    { path: '/livros', component: () => import('@/views/livros/LivroListaView.vue') },
    { path: '/livros/novo', component: () => import('@/views/livros/LivroFormView.vue') },
    { path: '/livros/:id/editar', component: () => import('@/views/livros/LivroFormView.vue') },
    { path: '/livros/:id', component: () => import('@/views/livros/LivroDetalheView.vue') },
    { path: '/exemplares/novo', component: () => import('@/views/livros/ExemplarFormView.vue') },

    { path: '/generos', component: () => import('@/views/cadastros/GeneroView.vue') },
    { path: '/localizacoes', component: () => import('@/views/cadastros/LocalizacaoView.vue') },

    { path: '/aquisicoes', component: () => import('@/views/aquisicoes/AquisicaoListaView.vue') },
    { path: '/aquisicoes/nova', component: () => import('@/views/aquisicoes/AquisicaoFormView.vue') },
    { path: '/aquisicoes/:id/editar', component: () => import('@/views/aquisicoes/AquisicaoFormView.vue') },
    { path: '/aquisicoes/:id', component: () => import('@/views/aquisicoes/AquisicaoDetalheView.vue') },

    { path: '/fornecedores', component: () => import('@/views/fornecedores/FornecedorListaView.vue') },
    { path: '/fornecedores/novo', component: () => import('@/views/fornecedores/FornecedorFormView.vue') },
    { path: '/fornecedores/:id/editar', component: () => import('@/views/fornecedores/FornecedorFormView.vue') },

    { path: '/doadores', component: () => import('@/views/doadores/DoadorListaView.vue') },
    { path: '/doadores/novo', component: () => import('@/views/doadores/DoadorFormView.vue') },
    { path: '/doadores/:id/editar', component: () => import('@/views/doadores/DoadorFormView.vue') },

    { path: '/emprestimos', component: () => import('@/views/emprestimos/EmprestimoListaView.vue') },
    { path: '/emprestimos/novo', component: () => import('@/views/emprestimos/EmprestimoFormView.vue') },
    { path: '/devolucao', component: () => import('@/views/emprestimos/DevolucaoView.vue') },

    { path: '/:caminho(.*)*', redirect: '/' },
  ],
})

router.beforeEach((to) => {
  if (!to.meta.publica && !autenticado()) return { name: 'login', query: to.fullPath !== '/' ? { voltar: to.fullPath } : {} }
  if (to.name === 'login' && autenticado()) return '/'
})

export default router
