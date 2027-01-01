.PHONY: install dev lint test build clean ci clean
.ONESHELL:
SHELL := $(shell command -v bash)
.SHELLFLAGS := -eu -o pipefail -c

help:
	@grep -E '^[a-zA-Z0-9_-]+:.*## ' Makefile | \
		awk 'BEGIN {FS = ":.*## "}; {printf "%-20s %s\n", $$1, $$2}'

-include .env
export

# ==============================================================================
# dotnet commands
# ==============================================================================

dn-run: ## Run the dotnet project
	dotnet run --project ./app/todos.csproj 

dn-watch: ## Run the dotnet project with the watch command
	dotnet watch --project ./app/todos.csproj 


# ==============================================================================
# Databases 
# ==============================================================================

# List without running: make -n db-reset
db-reset: db-clear db-auth-up db-todos-up

db-clear: ## Delete the storage folder (part of reset)
	rm -rf storage

# -----------------------------------------------------------------------------
# Auth database
# -----------------------------------------------------------------------------

auth_migrations := ./migrations/auth
auth_db := ./storage/auth.sqlite3

db-auth-up: ## Create auth database
	mkdir -p storage
	GOOSE_MIGRATION_DIR=$(auth_migrations) \
	GOOSE_DBSTRING=$(auth_db) \
	goose up

db-auth-down: ## Roll back the last auth migration 
	GOOSE_MIGRATION_DIR=$(auth_migrations) \
	GOOSE_DBSTRING=$(auth_db) \
	goose down

db-auth-reset: ## Clear auth database
	GOOSE_MIGRATION_DIR=$(auth_migrations) \
	GOOSE_DBSTRING=$(auth_db) \
	goose down

# -----------------------------------------------------------------------------
# Todos database
# -----------------------------------------------------------------------------

todos_migrations := ./migrations/todos
todos_db := ./storage/todos.sqlite3

db-todos-up: ## Create todos database
	mkdir -p storage/tenants
	GOOSE_MIGRATION_DIR=$(todos_migrations) \
	GOOSE_DBSTRING=$(todos_db) \
	goose up

db-todos-down: ## Roll back the last todos migration
	GOOSE_MIGRATION_DIR=$(todos_migrations) \
	GOOSE_DBSTRING=$(todos_db) \
	goose down

db-todos-reset: ## Clear todos database
	GOOSE_MIGRATION_DIR=$(todos_migrations) \
	GOOSE_DBSTRING=$(todos_db) \
	goose reset 

# ==============================================================================
# bun commands 
# ==============================================================================

bun-build: bun-build-css bun-build-js

bun-build-js: ## Build js
	cd app
	bun run vite build

bun-watch-js: ## Watch js
	bun run vite build --watch

bun-build-css: ## Build css
	cd app
	bun run lightningcss \
	--bundle \
	--minify \
	--sourcemap \
	--targets \
	">= 0.25%" frontend/css/index.css -o wwwroot/css/application.css
