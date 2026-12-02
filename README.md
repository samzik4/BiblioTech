<p align="center">
  <img src="docs/logo.png" alt="BiblioTech" width="320" />
</p>

<p align="center">
  Sistema de gestão da biblioteca da <b>Escola Estadual de Ensino Fundamental Monteiro Lobato</b><br />
  Trabalho de Conclusão de Curso — IFRO Campus Ji-Paraná
</p>

<p align="center">
  <img alt="ASP.NET Core 8" src="https://img.shields.io/badge/ASP.NET%20Core-8-512BD4?logo=dotnet" />
  <img alt="Vue 3" src="https://img.shields.io/badge/Vue-3-42b883?logo=vuedotjs&logoColor=white" />
  <img alt="MySQL 8.4" src="https://img.shields.io/badge/MySQL-8.4-4479A1?logo=mysql&logoColor=white" />
  <img alt="Docker" src="https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white" />
</p>

---

## Sumário

- [Funcionalidades](#funcionalidades)
- [Regras de negócio](#regras-de-negócio)
- [Tecnologias](#tecnologias)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Como executar](#como-executar)
- [Desenvolvimento](#desenvolvimento)
- [Documentação](#documentação)

## Funcionalidades

| Módulo | O que faz |
|---|---|
| **Página inicial** | Painel com totais do acervo, empréstimos vencidos, gráfico por gênero e geração de relatórios para impressão |
| **Empréstimos** | Busca do aluno (nome ou matrícula) e do livro (título, autor ou ISBN) com a disponibilidade, ex.: `3 de 8`; o exemplar é escolhido automaticamente |
| **Devolução** | Registro da devolução com cálculo do atraso e da penalidade antes de salvar |
| **Livros e exemplares** | Cadastro de livros, exemplares com código automático, troca de localização e histórico de situação |
| **Gêneros e localizações** | Classificação dos livros e locais físicos (setor, estante e prateleira) |
| **Alunos** | Leitores da biblioteca, identificados pela matrícula, com histórico de empréstimos e penalidades |
| **Funcionários** | Pessoas com acesso ao sistema (login por e-mail e senha) |
| **Aquisições** | Entradas por compra (fornecedor) ou doação (doador) e lançamento dos exemplares recebidos |
| **Fornecedores e doadores** | Pessoa física ou jurídica, com validação de CPF/CNPJ; o doador pode ser vinculado a um aluno |

Todas as listagens têm pesquisa automática (a partir de 3 caracteres) e paginação de 10 itens.

## Regras de negócio

- Cada aluno pode ter no máximo **3 empréstimos ativos**, sempre **1 exemplar por empréstimo**.
- Aluno com **empréstimo em atraso** ou **penalidade ativa** não pode fazer novos empréstimos.
- Cada dia de atraso na devolução gera **2 dias de penalidade**. Se já houver penalidade ativa, a nova começa depois dela.
- A situação do exemplar muda sozinha para **Emprestado** e **Disponível**. **Perdido**, **Danificado** e **Descartado** são alterados manualmente, com justificativa, e ficam no histórico.
- O código do exemplar é gerado pela estante, prateleira e sequência, no formato `E01P02-0003`.
- Não é possível excluir registros que tenham dados ligados a eles (ex.: livro com exemplares). O sistema explica o motivo.
- O mesmo CPF/CNPJ não pode ser cadastrado ao mesmo tempo como fornecedor e como doador.

## Tecnologias

| Camada | Tecnologias |
|---|---|
| **API** | ASP.NET Core 8, Entity Framework Core (Pomelo MySQL), autenticação JWT, Swagger |
| **Banco de dados** | MySQL 8.4 (`bibliotech-api/Database/schema.sql`) |
| **Interface** | Vue 3, TypeScript, Vite, Vue Router, Axios, Chart.js, SweetAlert2 |
| **Implantação** | Docker Compose: MySQL, API e interface servida pelo Nginx |

## Estrutura do projeto

```text
.
├── bibliotech-api/        API REST (ASP.NET Core 8)
│   ├── Controllers/       Endpoints
│   ├── Services/          Regras de negócio
│   ├── Models/ Dtos/      Entidades e contratos
│   ├── Data/              DbContext e usuário inicial (seed)
│   └── Database/          schema.sql
├── bibliotech-front/      Interface (Vue 3 + Vite)
│   └── src/
│       ├── views/         Telas
│       ├── components/    Componentes compartilhados
│       └── services/      API e sessão
├── docs/                  Logo e materiais
├── docker-compose.yml
└── Makefile               Atalhos para rodar o projeto
```

## Como executar

**Requisitos:** Docker com Docker Compose e `make`.

```bash
make up
```

Esse comando cria o `.env` com senhas aleatórias (se ele ainda não existir) e sobe banco, API e interface. O sistema fica em **http://localhost:8080**.

| Login padrão | |
|---|---|
| E-mail | `admin@gmail.com` |
| Senha | `admin` |

> [!WARNING]
> O usuário `admin` é criado automaticamente na primeira execução. **Troque a senha antes de usar em produção**, em *Pessoas → Funcionários*.

**Outros comandos:**

| Comando | O que faz |
|---|---|
| `make logs` | Acompanha os logs da API e da interface |
| `make ps` | Mostra o status dos containers |
| `make down` | Para os containers |
| `make reset` | Apaga o banco e sobe tudo do zero |
| `make help` | Lista todos os comandos |

O banco é criado a partir do `schema.sql` na primeira execução e fica guardado no volume `dados`.

<details>
<summary>Sem make (somente Docker Compose)</summary>

```bash
cp .env.example .env   # defina as senhas, a JWT_CHAVE e a URL_PUBLICA
docker compose up -d --build
```

Para recriar o banco do zero: `docker compose down -v && docker compose up -d`.

</details>

## Desenvolvimento

Para editar com recarga automática, use três terminais:

```bash
make db      # MySQL na porta 3306, já com o schema
make api     # API em http://localhost:5190 (Swagger em /swagger)
make front   # Interface em http://localhost:5173
```

> [!TIP]
> Por padrão, `make front` usa a API do Docker (`make up`). Para usar a API local, rode `make front API_URL=http://localhost:5190`.

Requisitos para desenvolver: .NET SDK 8 e Node.js 20.

## Documentação

| Arquivo | Conteúdo |
|---|---|
| `projeto-software.docx` | Projeto de software (requisitos, casos de uso e modelagem) |
| `ALTERACOES-PROJETO-SOFTWARE.pdf` | Ajustes para o documento ficar igual ao sistema entregue |
| `modelo-logico-bibliotech.png` | Modelo lógico do banco de dados |
| `PENDENTES.md` | Pendências do projeto |
