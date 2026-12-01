# BiblioTech

Sistema de gestão da biblioteca da Escola Estadual de Ensino Fundamental Monteiro Lobato (TCC — IFRO Ji-Paraná).

| Pasta | Conteúdo |
|---|---|
| `bibliotech-api` | API REST em ASP.NET Core 8 + MySQL (`Database/schema.sql`) |
| `bibliotech-front` | Interface em Vue 3 + Vite |
| `docs` | Logo e materiais do projeto |

## Subir em um servidor (Docker)

Requisitos: Docker e Docker Compose.

```bash
cp .env.example .env   # edite as senhas, a JWT_CHAVE e a URL_PUBLICA
docker compose up -d --build
```

O sistema fica em `http://SEU_SERVIDOR:PORTA`. Login padrão: `admin@gmail.com` / `admin` (criado automaticamente ao subir a API). Troque a senha em produção.

- O banco é criado automaticamente a partir de `bibliotech-api/Database/schema.sql` no primeiro start (volume `dados`).
- Para recriar o banco do zero: `docker compose down -v && docker compose up -d`.

## Desenvolvimento

```bash
docker run -d --name bibliotech-db -p 3306:3306 -e MYSQL_ROOT_PASSWORD=root -e MYSQL_DATABASE=bibliotech \
  -e MYSQL_USER=bibliotech -e MYSQL_PASSWORD=bibliotech \
  -v "$PWD/bibliotech-api/Database/schema.sql:/docker-entrypoint-initdb.d/01-schema.sql:ro" mysql:8.4

cd bibliotech-api && dotnet run          # http://localhost:5190 (Swagger em /swagger)
cd bibliotech-front && npm install && npm run dev   # http://localhost:5173
```

## Regras de negócio implementadas

- Máximo de 3 empréstimos ativos por usuário; 1 exemplar por empréstimo.
- Usuário com penalidade ativa não pode emprestar.
- Atraso na devolução gera penalidade de 2 dias por dia de atraso.
- Situação do exemplar: "Emprestado" e "Disponível" automáticas; "Perdido", "Danificado" e "Descartado" manuais, com justificativa e histórico.
- Código do exemplar gerado pela estante, prateleira e sequência (ex.: `E01P02-0003`).
- Exclusões bloqueadas quando há registros relacionados, com mensagem explicando o motivo.
