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
# Databases 
# ==============================================================================

# List without running: make -n db-reset
db-reset: db-clear db-todos-up

db-clear: ## Delete the storage folder (part of reset)
	rm -rf storage

# -----------------------------------------------------------------------------
# Auth database
# -----------------------------------------------------------------------------

auth_migrations := ./migrations/auth
auth_db := ./storage/auth.sqlite3

db-auth-up: ## Create todos database (part of reset)
	mkdir -p storage
	GOOSE_MIGRATION_DIR=$(auth_migrations) \
	GOOSE_DBSTRING=$(auth_db) \
	goose up

db-auth-down: ## Clear auth database
	GOOSE_MIGRATION_DIR=$(auth_migrations) \
	GOOSE_DBSTRING=$(auth_db) \
	goose down


# -----------------------------------------------------------------------------
# Todos database
# -----------------------------------------------------------------------------

todos_migrations := ./migrations/todos
todos_db := ./storage/todos.sqlite3

db-todos-up: ## Create todos database (part of reset)
	mkdir -p storage
	GOOSE_MIGRATION_DIR=$(todos_migrations) \
	GOOSE_DBSTRING=$(todos_db) \
	goose up

db-todos-down: ## Clear todos database
	GOOSE_MIGRATION_DIR=$(todos_migrations) \
	GOOSE_DBSTRING=$(todos_db) \
	goose down
