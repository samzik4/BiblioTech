# Pendentes — BiblioTech

## Projeto de software (`projeto-software.docx`)

- [ ] **RF5.2 / CSU05** — remover CPF do usuário; matrícula é o identificador.
- [ ] **RF7.2 / CSU07** — incluir campo **gênero** no cadastro de livro (o dashboard CSU03 depende dele).
- [ ] **RF9.4 x RF10.16** — padronizar a localização: o sistema usa "setor, estante e prateleira".
- [ ] **RF02** — o "Nome:" da tabela está como "Realizar Login"; corrigir para "Cadastrar Conta".
- [ ] **RF02 2.2** — incluir **Senha** nos campos (o CSU02 já tem).
- [ ] **RF8 (7.13)** — numeração errada; corrigir para 8.13.
- [ ] **Protótipo** — títulos trocados: "RF16 – Cadastrar Empréstimos" deve ser RF14.
- [ ] **Figura 9 (ER)** — refazer no Workbench a partir de `bibliotech-api/Database/schema.sql` (Database → Reverse Engineer).
- [ ] Citar no documento: prazo padrão de empréstimo de 7 dias (editável na tela) e o formato do código do exemplar (`E01P02-0003`).
- [ ] **RF4** — numeração começa em 4.2 (falta 4.1).
- [ ] **RF10.3** — incluir "valor da aquisição" (está no protótipo e no sistema, falta no requisito).
- [ ] **Novos RFs** — o sistema tem telas que não estão no documento: cadastro/consulta de **Gêneros**, **Localizações** e **Doadores**, e consulta do **histórico do exemplar**. Criar RFs (ou citar como parte de RF07, RF09 e RF10).

## Banco de dados — o que mudou em relação à Figura 9

Atualizar a Figura 9 (e o texto do modelo, se houver) com estas mudanças. Fonte oficial: `bibliotech-api/Database/schema.sql`. Regra: cada par de tabelas se liga uma única vez.

**Tabelas novas**
- [ ] **Genero** (`id_gen`, `nome_gen`) — `Livro.id_gen_fk` (1 gênero : N livros). Necessária para o gráfico do dashboard (CSU03).

**Funcionario**
- [ ] Novos campos: `senha_hash_fun` (login), `token_reset_fun` e `token_reset_expira_fun` ("Esqueceu a senha?").
- [ ] CPF e e-mail únicos.

**Usuario**
- [ ] Removidos `CPF_usu` e `CEP_usu`. A matrícula (`matricula_usu`, única) é o identificador.
- [ ] Novo campo `data_cadastro_usu`.

**Livro**
- [ ] `AnoPublicacao_liv` passou de YEAR para SMALLINT (YEAR não aceita anos antes de 1901).
- [ ] ISBN único; título até 255 e sinopse até 2000 caracteres.

**Localizacao**
- [ ] Campos: `setor_loc`, `numero_estante_loc`, `numero_prateleira_loc`. A combinação dos três é única.

**Exemplar**
- [ ] `codigo_exe` único, gerado como `E{estante}P{prateleira}-{sequência}`.
- [ ] Novo campo `data_cadastro_exe`.
- [ ] Ligação com ItemAquisicao por FK composta (`id_item_aqui_fk` + `id_liv_fk`), o que impede ligar o exemplar a uma aquisição de outro livro. A ligação é opcional.

**StatusExemplar**
- [ ] Valores fixos: 1 Disponível, 2 Emprestado, 3 Perdido, 4 Danificado, 5 Descartado.

**HistoricoStatusExemplar**
- [ ] Uma única ligação com StatusExemplar (`id_sta_exe_fk`, situação registrada) e com Funcionario. A situação anterior vem do registro anterior.
- [ ] A data passou de DATE para DATETIME.

**Fornecedor**
- [ ] `cnpj_forn`, `razao_social_forn` e `nome_fantasia_forn` foram trocados por `tipo_pessoa_forn` (PF/PJ), `cpf_cnpj_forn` (único) e `nome_forn` (RF12 pede "CPF ou CNPJ").

**Doador**
- [ ] `tipo_pessoa_doa` (PF/PJ) e `cpf_cnpj_doa` único.
- [ ] O vínculo com Usuario é opcional e único: um usuário só pode ser um doador (1:0..1).

**Aquisicao**
- [ ] Novo campo `valor_aqui` (está no protótipo).
- [ ] Regra (CHECK): Compra exige fornecedor e modalidade; Doação exige doador. Nunca os dois.

**ItemAquisicao**
- [ ] Quantidade maior que 0; o mesmo livro só aparece uma vez por aquisição.

**Emprestimo**
- [ ] `Status_emp` aceita só **Ativo** ou **Devolvido**. "Vencido" não é gravado: é calculado (Ativo com data prevista menor que hoje).
- [ ] Um exemplar só pode ter 1 empréstimo ativo (garantido pelo banco).

**Penalidade**
- [ ] Removido `id_usu_fk`: o usuário vem pelo empréstimo (era redundante).
- [ ] Relação com Emprestimo passou a 1:0..1 (no máximo 1 penalidade por empréstimo).
- [ ] `dias_penalidade_pen` é calculado automaticamente (dias de atraso × 2).

## Sistema

- [x] Schema novo aplicado (`bibliotech-api/Database/schema.sql`).
- [x] API reescrita para o schema novo, com regras dos RFs e mensagens de erro em exclusões vinculadas.
- [x] Front reescrito: todas as telas dos RF01–RF17.
- [x] Docker (`docker-compose.yml`): MySQL + API + front (nginx).
- [ ] Configurar SMTP no `.env` do servidor para o "Esqueceu a senha?" enviar e-mail.
- [ ] Definir servidor/domínio e HTTPS (ex.: proxy com Caddy ou Nginx + Let's Encrypt).
