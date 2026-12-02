# NovelHub

Aplikacja webowa do czytania powieści online: katalog z filtrami, czytnik z ustawieniami, konta, biblioteka z postępem czytania, oceny i komentarze. Backend: ASP.NET Core 9 + EF Core (SQL Server). Frontend: Vue 3 + Vite.

Teksty pochodzą z [Wolnych Lektur](https://wolnelektury.pl) (domena publiczna); źródło, licencja i autorstwo okładki są podane na stronie każdej powieści.

## Szybki start

```bash
cp .env.example .env      # ustaw MSSQL_SA_PASSWORD i JWT_KEY
docker compose up --build
```

- Aplikacja: http://localhost:5173
- API i Swagger: http://localhost:5193/swagger
- Konto demo: `demo` / `Demo1234`

Architektura, opis API, komendy i reguły biznesowe (specyfikacja do testów) są w [CLAUDE.md](CLAUDE.md).
