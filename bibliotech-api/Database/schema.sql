SET NAMES utf8mb4;
CREATE DATABASE IF NOT EXISTS bibliotech CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE bibliotech;

CREATE TABLE Funcionario (
    id_fun                 INT AUTO_INCREMENT PRIMARY KEY,
    nome_fun               VARCHAR(100) NOT NULL,
    cpf_fun                CHAR(11)     NOT NULL,
    data_admissao_fun      DATE         NOT NULL,
    telefone_fun           VARCHAR(20)  NOT NULL,
    email_fun              VARCHAR(150) NOT NULL,
    senha_hash_fun         VARCHAR(255) NOT NULL,
    token_reset_fun        VARCHAR(255) NULL,
    token_reset_expira_fun DATETIME     NULL,
    ativo_fun              BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_fun_cpf   UNIQUE (cpf_fun),
    CONSTRAINT uq_fun_email UNIQUE (email_fun)
);

CREATE TABLE Usuario (
    id_usu            INT AUTO_INCREMENT PRIMARY KEY,
    nome_usu          VARCHAR(100) NOT NULL,
    email_usu         VARCHAR(150) NOT NULL,
    matricula_usu     VARCHAR(30)  NOT NULL,
    telefone_usu      VARCHAR(20)  NOT NULL,
    data_cadastro_usu DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_usu_matricula UNIQUE (matricula_usu)
);

CREATE TABLE Genero (
    id_gen   INT AUTO_INCREMENT PRIMARY KEY,
    nome_gen VARCHAR(60) NOT NULL,
    CONSTRAINT uq_gen_nome UNIQUE (nome_gen)
);

CREATE TABLE Livro (
    id_liv             INT AUTO_INCREMENT PRIMARY KEY,
    titulo_liv         VARCHAR(255)  NOT NULL,
    autor_liv          VARCHAR(150)  NOT NULL,
    editora_liv        VARCHAR(100)  NOT NULL,
    sinopse_liv        VARCHAR(2000) NULL,
    ano_publicacao_liv SMALLINT      NOT NULL,
    isbn_liv           VARCHAR(17)   NOT NULL,
    data_cadastro_liv  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_gen_fk          INT           NOT NULL,
    CONSTRAINT uq_liv_isbn UNIQUE (isbn_liv),
    CONSTRAINT fk_liv_gen  FOREIGN KEY (id_gen_fk) REFERENCES Genero (id_gen),
    INDEX ix_liv_titulo (titulo_liv),
    INDEX ix_liv_autor  (autor_liv)
);

CREATE TABLE Localizacao (
    id_loc                INT AUTO_INCREMENT PRIMARY KEY,
    setor_loc             VARCHAR(45) NOT NULL,
    numero_estante_loc    INT         NOT NULL,
    numero_prateleira_loc INT         NOT NULL,
    CONSTRAINT uq_loc UNIQUE (setor_loc, numero_estante_loc, numero_prateleira_loc),
    CONSTRAINT ck_loc_numeros CHECK (numero_estante_loc > 0 AND numero_prateleira_loc > 0)
);

CREATE TABLE StatusExemplar (
    id_sta_exe   TINYINT     PRIMARY KEY,
    nome_sta_exe VARCHAR(20) NOT NULL,
    CONSTRAINT uq_sta_exe_nome UNIQUE (nome_sta_exe)
);

CREATE TABLE Fornecedor (
    id_forn          INT AUTO_INCREMENT PRIMARY KEY,
    tipo_pessoa_forn ENUM('PF','PJ') NOT NULL,
    cpf_cnpj_forn    VARCHAR(14)  NOT NULL,
    nome_forn        VARCHAR(150) NOT NULL,
    telefone_forn    VARCHAR(20)  NOT NULL,
    email_forn       VARCHAR(150) NOT NULL,
    CONSTRAINT uq_forn_doc UNIQUE (cpf_cnpj_forn)
);

CREATE TABLE Doador (
    id_doa          INT AUTO_INCREMENT PRIMARY KEY,
    tipo_pessoa_doa ENUM('PF','PJ') NOT NULL,
    cpf_cnpj_doa    VARCHAR(14)  NOT NULL,
    nome_doa        VARCHAR(150) NOT NULL,
    telefone_doa    VARCHAR(20)  NULL,
    email_doa       VARCHAR(150) NULL,
    id_usu_fk       INT          NULL,
    CONSTRAINT uq_doa_doc UNIQUE (cpf_cnpj_doa),
    CONSTRAINT uq_doa_usu UNIQUE (id_usu_fk),
    CONSTRAINT fk_doa_usu FOREIGN KEY (id_usu_fk) REFERENCES Usuario (id_usu)
);

CREATE TABLE Aquisicao (
    id_aqui                INT AUTO_INCREMENT PRIMARY KEY,
    tipo_aqui              ENUM('Compra','Doacao') NOT NULL,
    data_aqui              DATE          NOT NULL,
    modalidade_compra_aqui VARCHAR(45)   NULL,
    numero_processo_aqui   VARCHAR(45)   NULL,
    valor_aqui             DECIMAL(12,2) NULL,
    observacao_aqui        VARCHAR(500)  NULL,
    id_forn_fk             INT           NULL,
    id_doa_fk              INT           NULL,
    id_fun_fk              INT           NOT NULL,
    CONSTRAINT fk_aqui_forn FOREIGN KEY (id_forn_fk) REFERENCES Fornecedor (id_forn),
    CONSTRAINT fk_aqui_doa  FOREIGN KEY (id_doa_fk)  REFERENCES Doador (id_doa),
    CONSTRAINT fk_aqui_fun  FOREIGN KEY (id_fun_fk)  REFERENCES Funcionario (id_fun),
    CONSTRAINT ck_aqui_valor CHECK (valor_aqui IS NULL OR valor_aqui >= 0),
    CONSTRAINT ck_aqui_origem CHECK (
        (tipo_aqui = 'Compra' AND id_forn_fk IS NOT NULL AND id_doa_fk IS NULL
                              AND modalidade_compra_aqui IS NOT NULL)
     OR (tipo_aqui = 'Doacao' AND id_doa_fk IS NOT NULL AND id_forn_fk IS NULL
                              AND modalidade_compra_aqui IS NULL AND numero_processo_aqui IS NULL
                              AND valor_aqui IS NULL)
    )
);

CREATE TABLE ItemAquisicao (
    id_item_aqui         INT AUTO_INCREMENT PRIMARY KEY,
    quantidade_item_aqui INT NOT NULL,
    id_aqui_fk           INT NOT NULL,
    id_liv_fk            INT NOT NULL,
    CONSTRAINT ck_item_qtd      CHECK (quantidade_item_aqui > 0),
    CONSTRAINT uq_item_aqui_liv UNIQUE (id_aqui_fk, id_liv_fk),
    CONSTRAINT uq_item_liv      UNIQUE (id_item_aqui, id_liv_fk),
    CONSTRAINT fk_item_aqui FOREIGN KEY (id_aqui_fk) REFERENCES Aquisicao (id_aqui) ON DELETE CASCADE,
    CONSTRAINT fk_item_liv  FOREIGN KEY (id_liv_fk)  REFERENCES Livro (id_liv)
);

CREATE TABLE Exemplar (
    id_exe            INT AUTO_INCREMENT PRIMARY KEY,
    codigo_exe        VARCHAR(30) NOT NULL,
    data_cadastro_exe DATETIME    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_liv_fk         INT         NOT NULL,
    id_loc_fk         INT         NOT NULL,
    id_sta_exe_fk     TINYINT     NOT NULL DEFAULT 1,
    id_item_aqui_fk   INT         NULL,
    CONSTRAINT uq_exe_codigo UNIQUE (codigo_exe),
    CONSTRAINT fk_exe_liv  FOREIGN KEY (id_liv_fk)     REFERENCES Livro (id_liv),
    CONSTRAINT fk_exe_loc  FOREIGN KEY (id_loc_fk)     REFERENCES Localizacao (id_loc),
    CONSTRAINT fk_exe_sta  FOREIGN KEY (id_sta_exe_fk) REFERENCES StatusExemplar (id_sta_exe),
    CONSTRAINT fk_exe_item FOREIGN KEY (id_item_aqui_fk, id_liv_fk)
        REFERENCES ItemAquisicao (id_item_aqui, id_liv_fk)
);

CREATE TABLE HistoricoStatusExemplar (
    id_his_sta_exe     INT AUTO_INCREMENT PRIMARY KEY,
    data_alteracao_his DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    descricao_his      VARCHAR(500) NULL,
    id_exe_fk          INT          NOT NULL,
    id_sta_exe_fk      TINYINT      NOT NULL,
    id_fun_fk          INT          NOT NULL,
    CONSTRAINT fk_his_exe     FOREIGN KEY (id_exe_fk)          REFERENCES Exemplar (id_exe) ON DELETE CASCADE,
    CONSTRAINT fk_his_sta     FOREIGN KEY (id_sta_exe_fk)      REFERENCES StatusExemplar (id_sta_exe),
    CONSTRAINT fk_his_fun     FOREIGN KEY (id_fun_fk)          REFERENCES Funcionario (id_fun),
    INDEX ix_his_exe_data (id_exe_fk, data_alteracao_his)
);

CREATE TABLE Emprestimo (
    id_emp                      INT AUTO_INCREMENT PRIMARY KEY,
    data_emp                    DATE NOT NULL,
    data_prevista_devolucao_emp DATE NOT NULL,
    data_devolucao_emp          DATE NULL,
    status_emp                  ENUM('Ativo','Devolvido') NOT NULL DEFAULT 'Ativo',
    id_usu_fk                   INT NOT NULL,
    id_exe_fk                   INT NOT NULL,
    id_fun_fk                   INT NOT NULL,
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
    INDEX ix_emp_usu_status  (id_usu_fk, status_emp),
    INDEX ix_emp_status_prev (status_emp, data_prevista_devolucao_emp)
);

CREATE TABLE Penalidade (
    id_pen              INT AUTO_INCREMENT PRIMARY KEY,
    dias_atraso_pen     INT  NOT NULL,
    dias_penalidade_pen INT AS (dias_atraso_pen * 2) STORED,
    data_inicio_pen     DATE NOT NULL,
    data_fim_pen        DATE NOT NULL,
    id_emp_fk           INT  NOT NULL,
    CONSTRAINT uq_pen_emp    UNIQUE (id_emp_fk),
    CONSTRAINT ck_pen_atraso CHECK (dias_atraso_pen > 0),
    CONSTRAINT ck_pen_datas  CHECK (data_fim_pen >= data_inicio_pen),
    CONSTRAINT fk_pen_emp FOREIGN KEY (id_emp_fk) REFERENCES Emprestimo (id_emp)
);

INSERT INTO StatusExemplar (id_sta_exe, nome_sta_exe) VALUES
    (1, 'Disponível'), (2, 'Emprestado'), (3, 'Perdido'), (4, 'Danificado'), (5, 'Descartado');

INSERT INTO Genero (nome_gen) VALUES
    ('Romance'), ('Ficção Científica'), ('Fantasia'), ('Terror'), ('Drama'), ('Aventura'),
    ('Biografia'), ('História'), ('Humor'), ('Mistério'), ('Poesia'), ('Infantil'), ('Didático');
