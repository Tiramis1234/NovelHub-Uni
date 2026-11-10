# CLAUDE.md

NovelHub to aplikacja webowa do czytania light novel: lista serii, strona powieści, czytnik rozdziałów i komentarze. Projekt powstał na studia, a w osobnym etapie użytkownik pisze do niego testy.

## Stack

- **Backend** (`server/`): ASP.NET Core 9 (kontrolery), EF Core 9 z SQL Server i Swagger (Swashbuckle).
- **Frontend** (`client/`): Vue 3.5, vue-router 4 (history mode), Swiper, SCSS i Vite 7.
- **Baza**: SQL Server, schemat jest zarządzany migracjami EF Core.

## Struktura

```
server/
  Program.cs            # konfiguracja DI, CORS, Swagger, migracje przy starcie
  Controllers/          # NovelController, ChapterController, CommentController (trasy /api/...)
  Dtos/Dtos.cs          # DTO zwracane przez API
  models/               # encje: Novel, Chapter, Comments, User, Bookmark
  data/ApplicationDBContext.cs
  Migrations/           # migracje EF Core
  wwwroot/              # pliki statyczne (okładki), poza gitem
client/src/
  views/                # Home, Series, Novel, Chapter, Privacy
  elements/             # Navbar, Footer, Swiper
  router/index.js
  composables/useTheme.js
  styles/               # motywy jasny/ciemny (SCSS)
```

## Uruchamianie

### Docker (zalecane)

```bash
cp .env.example .env          # ustaw MSSQL_SA_PASSWORD
docker compose up --build
```

| Usługa   | Adres                          |
|----------|--------------------------------|
| frontend | http://localhost:5173          |
| API      | http://localhost:5193/api/...  |
| Swagger  | http://localhost:5193/swagger  |
| SQL      | localhost:1433 (login `sa`)    |

Migracje wykonują się automatycznie przy starcie backendu. Okładki z `server/wwwroot` są montowane jako wolumen.

### Lokalnie

```bash
cd server && dotnet run                 # API na http://localhost:5193
cd client && npm install && npm run dev # frontend na http://localhost:5173
```

Connection string ustawiamy zmienną `ConnectionStrings__DefaultConnection` (wartość w `appsettings.json` wskazuje lokalną instancję SQLEXPRESS autora).

### Migracje

```bash
cd server
dotnet ef migrations add <Nazwa>
dotnet ef database update
```

## Zasady

- **Nie pisz testów.** Nie twórz testów jednostkowych, integracyjnych ani e2e, nie zakładaj projektów testowych i nie dodawaj frameworków testowych (xUnit, NUnit, Vitest, Playwright itp.). Testy użytkownik pisze sam w osobnym etapie.
- **Bez atrybucji Claude** w commitach i PR: nie dodawaj `Co-Authored-By` ani „Generated with Claude Code”.
- Nie commituj `bin/`, `obj/`, `node_modules/`, `.env` ani haseł.
- Kod i identyfikatory piszemy po angielsku, a dokumentację po polsku.

## Znane pułapki

- Frontend ma na sztywno wpisany adres API `http://localhost:5193` w `views/*.vue`, więc backend musi być dostępny z przeglądarki na tym porcie.
- CORS przepuszcza tylko origin `http://localhost:5173`. `Program.cs` woła też `UseCors("AllowAll")`, ale taka polityka nie istnieje.
- Część `server/bin` i `server/obj` jest śledzona w gicie. Obrazy Dockera je pomijają (`.dockerignore`).
