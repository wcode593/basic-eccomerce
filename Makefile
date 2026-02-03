# =========================
# COMANDOS GENERALES
# =========================
restore:
	dotnet restore

build:
	dotnet build

run:
	dotnet run

watch:
	dotnet watch --project $(STARTUP_PROJECT)

clean:
	dotnet clean
	dotnet nuget locals all --clear

test:
	dotnet test

# =========================
# ENTITY FRAMEWORK
# =========================
ef-install:
	dotnet tool install --global dotnet-ef

ef-update:
	dotnet tool update --global dotnet-ef

migration:
ifndef name
	$(error Debes pasar el nombre de la migración. Ejemplo: make migration name=CreateUsers)
endif
	dotnet ef migrations add $(name)

migration-remove:
	dotnet ef migrations remove

migrate:
	dotnet ef database update

db-drop:
	dotnet ef database drop

# =========================
# ATAJOS
# =========================
dev: restore build run

reset-db: migration-remove migration-add db-update
