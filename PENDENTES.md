# Pendentes — BiblioTech

## Projeto de software (`projeto-software.docx`)

- [ ] **RF5.2 / CSU05** — remover CPF do usuário; matrícula é o identificador.
- [ ] **RF7.2 / CSU07** — incluir campo **gênero** no cadastro de livro (o dashboard CSU03 depende dele).
- [ ] **RF9.4 x RF10.16** — padronizar a localização: "estante, prateleira e **setor**" ou "**posição**".
- [ ] **RF02** — o "Nome:" da tabela está como "Realizar Login"; corrigir para "Cadastrar Conta".
- [ ] **RF02 2.2** — incluir **Senha** nos campos (o CSU02 já tem).
- [ ] **RF8 (7.13)** — numeração errada; corrigir para 8.13.
- [ ] **Protótipo** — títulos trocados: "RF16 – Cadastrar Empréstimos" deve ser RF14.
- [ ] **Figura 9 (ER)** — refazer no Workbench a partir de `bibliotech-api/database-v2.sql` (Database → Reverse Engineer).

## Esquema do banco (Figura 9 → `database-v2.sql`)

Já aplicado no `database-v2.sql`; falta refletir na Figura 9:

- [x] **Genero** — tabela nova; `Livro.id_gen_fk` (1:N).
- [x] **Funcionario** — `senha_hash_fun` + token de reset de senha; CPF e e-mail únicos.
- [x] **Usuario** — sem CPF e sem CEP; `matricula_usu` única.
- [x] **Penalidade** — removido `id_usu_fk` (o usuário vem pelo empréstimo); 0..1 por empréstimo; `dias_penalidade` = atraso × 2.
- [x] **Aquisicao** — Compra exige fornecedor; Doação exige doador (CHECK).
- [x] **Fornecedor** — `tipo_pessoa` + `cpf_cnpj` (antes só CNPJ).
- [x] **Doador** — vínculo com usuário opcional e único (1:0..1).
- [x] **Exemplar** — FK composta com ItemAquisicao (impede exemplar ligado a item de outro livro); código único.
- [x] **Emprestimo** — status `Ativo`/`Devolvido` ("Vencido" é calculado); 1 empréstimo ativo por exemplar; `id_fun_devolucao_fk`.
- [x] **HistoricoStatusExemplar** — guarda status anterior e novo; data com hora.
- [x] **Livro** — `ano_publicacao` em SMALLINT (YEAR não aceita antes de 1901); ISBN único.
- [ ] Testar de novo o `database-v2.sql` depois da remoção do CPF do usuário.

## API (`bibliotech-api`)

- [ ] Reescrever Models/Controllers para o schema novo (hoje: Cliente, Estoque, EmprestimoLivro).
- [ ] Regras na API: no máximo 3 empréstimos ativos (RF14.4), penalidade ativa bloqueia (RF14.5), descrição obrigatória ao mudar o status manualmente (RF8.9).
