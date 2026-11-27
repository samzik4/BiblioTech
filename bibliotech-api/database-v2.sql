-- =====================================================================
-- BiblioTech - Modelo físico v2 (MySQL 8.0.16+)
-- Revisão do modelo lógico (Figura 9) alinhada ao Documento de Requisitos.
-- Mantém a nomenclatura do diagrama (id_xxx, _fk).
-- =====================================================================

DROP DATABASE IF EXISTS bibliotech;
CREATE DATABASE bibliotech CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE bibliotech;

-- ---------------------------------------------------------------------
-- Funcionário (RF01, RF02, CSU01 FA2)
-- ---------------------------------------------------------------------
CREATE TABLE Funcionario (
    id_fun                 INT AUTO_INCREMENT PRIMARY KEY,
    nome_fun               VARCHAR(100) NOT NULL,
    cpf_fun                CHAR(11)     NOT NULL,
    data_admissao_fun      DATE         NOT NULL,
    telefone_fun           VARCHAR(20)  NOT NULL,
    email_fun              VARCHAR(150) NOT NULL,
    senha_hash_fun         VARCHAR(255) NOT NULL,           -- CSU02: senha (guardar hash, nunca texto puro)
    token_reset_fun        VARCHAR(255) NULL,               -- CSU01 FA2: "Esqueceu a senha"
    token_reset_expira_fun DATETIME     NULL,
    CONSTRAINT uq_fun_cpf   UNIQUE (cpf_fun),               -- RF02 2.6 / CSU02 FA2
    CONSTRAINT uq_fun_email UNIQUE (email_fun)
);

-- ---------------------------------------------------------------------
-- Usuário da biblioteca (RF05, RF06) - alunos e professores
-- ---------------------------------------------------------------------
CREATE TABLE Usuario (
    id_usu        INT AUTO_INCREMENT PRIMARY KEY,
    nome_usu      VARCHAR(100) NOT NULL,
    email_usu     VARCHAR(150) NOT NULL,
    matricula_usu VARCHAR(30)  NOT NULL,                    -- identificador do usuário (sem CPF)
    telefone_usu  VARCHAR(20)  NOT NULL,
    CONSTRAINT uq_usu_matricula UNIQUE (matricula_usu)      -- RF14.2 / RF15.2 / RF16.3 buscam por matrícula
);

-- ---------------------------------------------------------------------
-- Acervo (RF07, RF08)
-- ---------------------------------------------------------------------
CREATE TABLE Genero (                                       -- CSU03: gráfico de gêneros mais emprestados
    id_gen   INT AUTO_INCREMENT PRIMARY KEY,
    nome_gen VARCHAR(60) NOT NULL,
    CONSTRAINT uq_gen_nome UNIQUE (nome_gen)
);

CREATE TABLE Livro (
    id_liv              INT AUTO_INCREMENT PRIMARY KEY,
    titulo_liv          VARCHAR(255)  NOT NULL,
    autor_liv           VARCHAR(150)  NOT NULL,
    editora_liv         VARCHAR(100)  NOT NULL,
    sinopse_liv         VARCHAR(2000) NULL,                 -- RF7.2: único campo opcional
    ano_publicacao_liv  SMALLINT      NOT NULL,             -- YEAR só aceita 1901-2155
    isbn_liv            VARCHAR(17)   NOT NULL,
    data_cadastro_liv   DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_gen_fk           INT           NOT NULL,
    CONSTRAINT uq_liv_isbn UNIQUE (isbn_liv),
    CONSTRAINT fk_liv_gen  FOREIGN KEY (id_gen_fk) REFERENCES Genero (id_gen),
    INDEX ix_liv_titulo (titulo_liv),                       -- RF8.4: pesquisa por título/autor
    INDEX ix_liv_autor  (autor_liv)
);

CREATE TABLE Localizacao (                                  -- RF9.4 / RF10.16
    id_loc             INT AUTO_INCREMENT PRIMARY KEY,
    setor_loc          VARCHAR(45) NOT NULL,
    numero_estante_loc INT         NOT NULL,
    numero_prateleira_loc INT      NOT NULL,
    CONSTRAINT uq_loc UNIQUE (setor_loc, numero_estante_loc, numero_prateleira_loc)
);

CREATE TABLE StatusExemplar (                               -- RF8.8, 8.10, 8.11, 9.10
    id_sta_exe   TINYINT     PRIMARY KEY,
    nome_sta_exe VARCHAR(20) NOT NULL,
    CONSTRAINT uq_sta_exe_nome UNIQUE (nome_sta_exe)
);

-- ---------------------------------------------------------------------
-- Aquisições (RF10 a RF13)
-- ---------------------------------------------------------------------
CREATE TABLE Fornecedor (                                   -- RF12: todos os campos obrigatórios
    id_forn          INT AUTO_INCREMENT PRIMARY KEY,
    tipo_pessoa_forn ENUM('PF','PJ') NOT NULL,
    cpf_cnpj_forn    VARCHAR(14)  NOT NULL,                 -- RF12.2: CPF ou CNPJ
    nome_forn        VARCHAR(150) NOT NULL,                 -- nome / razão social
    telefone_forn    VARCHAR(20)  NOT NULL,
    email_forn       VARCHAR(150) NOT NULL,
    CONSTRAINT uq_forn_doc UNIQUE (cpf_cnpj_forn)           -- RF13.4
);

CREATE TABLE Doador (                                       -- RF10.8
    id_doa          INT AUTO_INCREMENT PRIMARY KEY,
    tipo_pessoa_doa ENUM('PF','PJ') NOT NULL,
    cpf_cnpj_doa    VARCHAR(14)  NOT NULL,
    nome_doa        VARCHAR(150) NOT NULL,
    telefone_doa    VARCHAR(20)  NULL,
    email_doa       VARCHAR(150) NULL,
    id_usu_fk       INT          NULL,                      -- RF10.9: vínculo opcional com Usuário
    CONSTRAINT uq_doa_doc UNIQUE (cpf_cnpj_doa),            -- RF10.5
    CONSTRAINT uq_doa_usu UNIQUE (id_usu_fk),               -- um usuário = no máximo um doador
    CONSTRAINT fk_doa_usu FOREIGN KEY (id_usu_fk) REFERENCES Usuario (id_usu)
);

CREATE TABLE Aquisicao (
    id_aqui                INT AUTO_INCREMENT PRIMARY KEY,
    tipo_aqui              ENUM('Compra','Doacao') NOT NULL, -- RF10.2
    data_aqui              DATE         NOT NULL,
    modalidade_compra_aqui VARCHAR(45)  NULL,               -- RF10.3 (só Compra)
    numero_processo_aqui   VARCHAR(45)  NULL,               -- RF10.3 processo/licitação (só Compra)
    observacao_aqui        VARCHAR(500) NULL,
    id_forn_fk             INT          NULL,
    id_doa_fk              INT          NULL,
    id_fun_fk              INT          NOT NULL,           -- funcionário que registrou
    CONSTRAINT fk_aqui_forn FOREIGN KEY (id_forn_fk) REFERENCES Fornecedor (id_forn),
    CONSTRAINT fk_aqui_doa  FOREIGN KEY (id_doa_fk)  REFERENCES Doador (id_doa),
    CONSTRAINT fk_aqui_fun  FOREIGN KEY (id_fun_fk)  REFERENCES Funcionario (id_fun),
    -- RF10.12: Compra exige fornecedor; Doação exige doador; nunca os dois
    CONSTRAINT ck_aqui_origem CHECK (
        (tipo_aqui = 'Compra' AND id_forn_fk IS NOT NULL AND id_doa_fk IS NULL
                              AND modalidade_compra_aqui IS NOT NULL)
     OR (tipo_aqui = 'Doacao' AND id_doa_fk IS NOT NULL AND id_forn_fk IS NULL
                              AND modalidade_compra_aqui IS NULL AND numero_processo_aqui IS NULL)
    )
);

CREATE TABLE ItemAquisicao (                                -- RF10.10: livros + quantidade prevista
    id_item_aqui         INT AUTO_INCREMENT PRIMARY KEY,
    quantidade_item_aqui INT NOT NULL,
    id_aqui_fk           INT NOT NULL,
    id_liv_fk            INT NOT NULL,
    CONSTRAINT ck_item_qtd       CHECK (quantidade_item_aqui > 0),
    CONSTRAINT uq_item_aqui_liv  UNIQUE (id_aqui_fk, id_liv_fk),   -- mesmo livro 1x por aquisição
    CONSTRAINT uq_item_liv       UNIQUE (id_item_aqui, id_liv_fk), -- alvo da FK composta do Exemplar
    CONSTRAINT fk_item_aqui FOREIGN KEY (id_aqui_fk) REFERENCES Aquisicao (id_aqui) ON DELETE CASCADE,
    CONSTRAINT fk_item_liv  FOREIGN KEY (id_liv_fk)  REFERENCES Livro (id_liv)
);

-- ---------------------------------------------------------------------
-- Exemplar (RF08, RF09, RF10.13-10.19)
-- ---------------------------------------------------------------------
CREATE TABLE Exemplar (
    id_exe            INT AUTO_INCREMENT PRIMARY KEY,
    codigo_exe        VARCHAR(30) NOT NULL,                 -- RF9.5: estante+prateleira+sequencial
    data_cadastro_exe DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_liv_fk         INT         NOT NULL,
    id_loc_fk         INT         NOT NULL,                 -- RF9.6: só cadastra com localização
    id_sta_exe_fk     TINYINT     NOT NULL DEFAULT 1,       -- RF9.10: inicia "Disponível"
    id_item_aqui_fk   INT         NULL,                     -- RF9.7: aquisição opcional
    CONSTRAINT uq_exe_codigo UNIQUE (codigo_exe),           -- RF9.9
    CONSTRAINT fk_exe_liv FOREIGN KEY (id_liv_fk)     REFERENCES Livro (id_liv),
    CONSTRAINT fk_exe_loc FOREIGN KEY (id_loc_fk)     REFERENCES Localizacao (id_loc),
    CONSTRAINT fk_exe_sta FOREIGN KEY (id_sta_exe_fk) REFERENCES StatusExemplar (id_sta_exe),
    -- garante que o exemplar pertence ao MESMO livro do item de aquisição
    CONSTRAINT fk_exe_item FOREIGN KEY (id_item_aqui_fk, id_liv_fk)
        REFERENCES ItemAquisicao (id_item_aqui, id_liv_fk)
);

CREATE TABLE HistoricoStatusExemplar (                      -- RF8.12
    id_his_sta_exe        INT AUTO_INCREMENT PRIMARY KEY,
    data_alteracao_his    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    descricao_his         VARCHAR(500) NULL,                -- RF8.9: obrigatória em alteração manual (validar na API)
    id_exe_fk             INT          NOT NULL,
    id_sta_anterior_fk    TINYINT      NULL,
    id_sta_novo_fk        TINYINT      NOT NULL,
    id_fun_fk             INT          NOT NULL,            -- "nome" de quem alterou
    CONSTRAINT fk_his_exe     FOREIGN KEY (id_exe_fk)          REFERENCES Exemplar (id_exe),
    CONSTRAINT fk_his_sta_ant FOREIGN KEY (id_sta_anterior_fk) REFERENCES StatusExemplar (id_sta_exe),
    CONSTRAINT fk_his_sta_nov FOREIGN KEY (id_sta_novo_fk)     REFERENCES StatusExemplar (id_sta_exe),
    CONSTRAINT fk_his_fun     FOREIGN KEY (id_fun_fk)          REFERENCES Funcionario (id_fun),
    INDEX ix_his_exe_data (id_exe_fk, data_alteracao_his)
);

-- ---------------------------------------------------------------------
-- Empréstimo e Penalidade (RF14, RF15, RF16)
-- ---------------------------------------------------------------------
CREATE TABLE Emprestimo (                                   -- RF14.7: 1 exemplar por empréstimo
    id_emp                     INT AUTO_INCREMENT PRIMARY KEY,
    data_emp                   DATE NOT NULL,
    data_prevista_devolucao_emp DATE NOT NULL,
    data_devolucao_emp         DATE NULL,
    status_emp                 ENUM('Ativo','Devolvido') NOT NULL DEFAULT 'Ativo',
    -- "Vencido" NÃO é gravado: é Ativo com data_prevista < hoje (sempre atualizado, RF16.7)
    id_usu_fk                  INT NOT NULL,
    id_exe_fk                  INT NOT NULL,
    id_fun_fk                  INT NOT NULL,                -- quem registrou o empréstimo
    id_fun_devolucao_fk        INT NULL,                    -- quem registrou a devolução
    -- no máximo 1 empréstimo ativo por exemplar
    exe_ativo_emp INT AS (IF(status_emp = 'Ativo', id_exe_fk, NULL)) STORED,
    CONSTRAINT uq_emp_exe_ativo UNIQUE (exe_ativo_emp),
    CONSTRAINT ck_emp_datas CHECK (data_prevista_devolucao_emp >= data_emp),
    CONSTRAINT ck_emp_devolucao CHECK (
        (status_emp = 'Ativo'     AND data_devolucao_emp IS NULL)
     OR (status_emp = 'Devolvido' AND data_devolucao_emp IS NOT NULL AND data_devolucao_emp >= data_emp)
    ),
    CONSTRAINT fk_emp_usu     FOREIGN KEY (id_usu_fk)           REFERENCES Usuario (id_usu),
    CONSTRAINT fk_emp_exe     FOREIGN KEY (id_exe_fk)           REFERENCES Exemplar (id_exe),
    CONSTRAINT fk_emp_fun     FOREIGN KEY (id_fun_fk)           REFERENCES Funcionario (id_fun),
    CONSTRAINT fk_emp_fun_dev FOREIGN KEY (id_fun_devolucao_fk) REFERENCES Funcionario (id_fun),
    INDEX ix_emp_usu_status (id_usu_fk, status_emp),        -- RF14.4: < 3 ativos por usuário
    INDEX ix_emp_status_prev (status_emp, data_prevista_devolucao_emp)  -- dashboard: vencidos
);

CREATE TABLE Penalidade (                                   -- RF15.5, 15.6: 2 dias por dia de atraso
    id_pen          INT AUTO_INCREMENT PRIMARY KEY,
    dias_atraso_pen INT  NOT NULL,
    dias_penalidade_pen INT AS (dias_atraso_pen * 2) STORED,
    data_inicio_pen DATE NOT NULL,
    data_fim_pen    DATE NOT NULL,
    id_emp_fk       INT  NOT NULL,                          -- usuário vem do empréstimo (sem id_usu redundante)
    CONSTRAINT uq_pen_emp UNIQUE (id_emp_fk),               -- no máximo 1 penalidade por empréstimo
    CONSTRAINT ck_pen_atraso CHECK (dias_atraso_pen > 0),
    CONSTRAINT ck_pen_datas  CHECK (data_fim_pen >= data_inicio_pen),
    CONSTRAINT fk_pen_emp FOREIGN KEY (id_emp_fk) REFERENCES Emprestimo (id_emp)
);

-- ---------------------------------------------------------------------
-- Dados fixos
-- ---------------------------------------------------------------------
INSERT INTO StatusExemplar (id_sta_exe, nome_sta_exe) VALUES
    (1, 'Disponível'), (2, 'Emprestado'), (3, 'Perdido'), (4, 'Danificado'), (5, 'Descartado');

INSERT INTO Genero (nome_gen) VALUES
    ('Romance'), ('Ficção Científica'), ('Fantasia'), ('Terror'), ('Drama'), ('Aventura'),
    ('Biografia'), ('História'), ('Humor'), ('Mistério'), ('Poesia'), ('Infantil'), ('Didático');

-- ---------------------------------------------------------------------
-- Consultas de apoio às regras (usar na API)
-- ---------------------------------------------------------------------
-- RF14.4: empréstimos ativos do usuário (bloquear se >= 3)
--   SELECT COUNT(*) FROM Emprestimo WHERE id_usu_fk = ? AND status_emp = 'Ativo';
-- RF14.5: penalidade ativa
--   SELECT 1 FROM Penalidade p JOIN Emprestimo e ON e.id_emp = p.id_emp_fk
--    WHERE e.id_usu_fk = ? AND CURDATE() BETWEEN p.data_inicio_pen AND p.data_fim_pen;
-- CSU03: empréstimos vencidos
--   SELECT * FROM Emprestimo WHERE status_emp = 'Ativo' AND data_prevista_devolucao_emp < CURDATE();
-- CSU03: gêneros mais emprestados
--   SELECT g.nome_gen, COUNT(*) FROM Emprestimo e JOIN Exemplar x ON x.id_exe = e.id_exe_fk
--     JOIN Livro l ON l.id_liv = x.id_liv_fk JOIN Genero g ON g.id_gen = l.id_gen_fk
--    GROUP BY g.nome_gen ORDER BY 2 DESC;
