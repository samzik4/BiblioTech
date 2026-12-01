.DEFAULT_GOAL := help
.PHONY: help env up down logs ps reset db db-stop db-reset api front

DB_CONTAINER := bibliotech-db
SCHEMA       := $(CURDIR)/bibliotech-api/Database/schema.sql

help: ## Lista os comandos
	@grep -E '^[a-zA-Z_-]+:.*?## ' $(MAKEFILE_LIST) | awk -F':.*?## ' '{printf "  \033[36mmake %-9s\033[0m %s\n", $$1, $$2}'

# ---------- Docker (tudo junto) ----------

env: ## Cria .env com senhas aleatórias (se não existir)
	@if [ -f .env ]; then echo ".env já existe"; else \
	  sed -e "s|^PORTA=.*|PORTA=8080|" \
	      -e "s|^URL_PUBLICA=.*|URL_PUBLICA=http://localhost:8080|" \
	      -e "s|^MYSQL_ROOT_PASSWORD=.*|MYSQL_ROOT_PASSWORD=$$(openssl rand -hex 16)|" \
	      -e "s|^MYSQL_PASSWORD=.*|MYSQL_PASSWORD=$$(openssl rand -hex 16)|" \
	      -e "s|^JWT_CHAVE=.*|JWT_CHAVE=$$(openssl rand -hex 32)|" \
	      .env.example > .env && echo ".env criado (porta 8080)"; fi

up: env ## Sobe db + api + front no Docker -> http://localhost:8080
	docker compose up -d --build
	@echo "Pronto: $$(grep ^URL_PUBLICA .env | cut -d= -f2)"

down: ## Para os containers
	docker compose down

logs: ## Logs da api e do front
	docker compose logs -f api web

ps: ## Status dos containers
	docker compose ps

reset: ## Apaga o banco e sobe tudo de novo
	docker compose down -v
	$(MAKE) up

# ---------- Desenvolvimento local (hot reload) ----------

db: ## Sobe só o MySQL na porta 3306
	@docker start $(DB_CONTAINER) 2>/dev/null || docker run -d --name $(DB_CONTAINER) -p 3306:3306 \
	  -e MYSQL_ROOT_PASSWORD=root -e MYSQL_DATABASE=bibliotech \
	  -e MYSQL_USER=bibliotech -e MYSQL_PASSWORD=bibliotech -e TZ=America/Porto_Velho \
	  -v "$(SCHEMA):/docker-entrypoint-initdb.d/01-schema.sql:ro" mysql:8.4
	@echo "Aguardando MySQL..."; until docker exec $(DB_CONTAINER) mysqladmin ping -h localhost -ubibliotech -pbibliotech --silent 2>/dev/null; do sleep 2; done; echo "MySQL ok"

db-stop: ## Para o MySQL de dev
	docker stop $(DB_CONTAINER)

db-reset: ## Recria o MySQL de dev do zero
	-docker rm -f $(DB_CONTAINER)
	$(MAKE) db

api: ## Roda a API (http://localhost:5190/swagger) — rode `make db` antes
	cd bibliotech-api && ASPNETCORE_ENVIRONMENT=Development dotnet watch run --no-launch-profile --urls http://localhost:5190

API_URL ?= http://localhost:8080

front: ## Front com hot reload (http://localhost:5173) usando API do Docker; API_URL=http://localhost:5190 p/ API local
	cd bibliotech-front && ([ -d node_modules ] || npm install) && VITE_PROXY=$(API_URL) npm run dev
