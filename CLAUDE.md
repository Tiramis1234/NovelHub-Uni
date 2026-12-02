# CLAUDE.md

NovelHub to aplikacja webowa do czytania powieści online: katalog z filtrami, strona powieści, czytnik rozdziałów, konta, biblioteka z postępem czytania, oceny, komentarze i licznik wyświetleń. Projekt powstał na studia, a w osobnym etapie użytkownik pisze do niego testy.

Reguły biznesowe z sekcji **Specyfikacja** są punktem odniesienia dla testów: testy sprawdzamy względem nich, nie względem tego, co akurat robi kod. Jeśli reguła się zmienia, najpierw aktualizujemy ją tutaj.

## Stack

- **Backend** (`server/`): ASP.NET Core 9 (kontrolery), EF Core 9 z SQL Server, JWT Bearer, `PasswordHasher<User>`, wbudowany rate limiter i Swagger.
- **Frontend** (`client/`): Vue 3.5 (`<script setup>`), vue-router 4, Pinia 3, SCSS z tokenami w zmiennych CSS, ikony `lucide-vue-next`, Swiper (karuzela) i Vite 7.
- **Dane startowe**: 13 lektur z [Wolnych Lektur](https://wolnelektury.pl) (domena publiczna) zaimportowanych narzędziem `tools/WlImporter`.

## Uruchamianie

### Docker (zalecane)

```bash
cp .env.example .env          # ustaw MSSQL_SA_PASSWORD i JWT_KEY (min. 32 znaki)
docker compose up --build
```

| Usługa   | Adres                          |
|----------|--------------------------------|
| frontend | http://localhost:5173          |
| API      | http://localhost:5193/api/...  |
| Swagger  | http://localhost:5193/swagger (przycisk „Authorize” przyjmuje token JWT) |
| SQL      | localhost:1433 (login `sa`)    |

Przy starcie backend wykonuje migracje. W środowisku Development, gdy baza nie ma żadnych powieści, wykonuje też seed. Okładki trafiają do wolumenu `server-wwwroot`. Pełny reset danych: `docker compose down -v`.

**Konta demo** (tylko seed w Development):

| Login | Hasło |
|---|---|
| `demo` | `Demo1234` |
| `czytelniczka` | `Czytam2024` |
| `krytyk` | `Krytyk123` |

Konto systemowe `WolneLektury` jest właścicielem wszystkich zaimportowanych powieści i nie da się na nie zalogować.

### Lokalnie

```bash
cd server && dotnet run                 # API na http://localhost:5193 (klucz JWT z appsettings.Development.json)
cd client && npm install && npm run dev # frontend na http://localhost:5173
```

- Connection string ustawiamy zmienną `ConnectionStrings__DefaultConnection`, bo wartość w `appsettings.json` wskazuje lokalny SQLEXPRESS autora.
- Adres API dla frontendu podajemy w `VITE_API_URL` (`client/.env.example`).
- Seed wyłączamy przez `Seed__Enabled=false`.

### Migracje

```bash
cd server
dotnet ef migrations add <Nazwa>
dotnet ef database update
```

### Import z Wolnych Lektur

```bash
dotnet run --project tools/WlImporter   # z katalogu głównego repo
```

Importer czyta listę slugów z `tools/WlImporter/books.txt`, pobiera metadane z API, a tekst w XML. Wynik zapisuje w `server/SeedData/novels.json.gz` (razem z okładkami w `server/SeedData/covers/`) i commitujemy go do repo, więc seed działa offline.

Reguły podziału na rozdziały:
- granicą rozdziału jest `naglowek_rozdzial`; gdy książka go nie ma, używamy `naglowek_czesc`;
- rozdział dłuższy niż 60 000 znaków dzielimy na separatorach linii;
- gatunki normalizuje `GenreMapper.cs`.

## Struktura

```
server/
  Program.cs                 # DI, JWT, CORS, rate limiter, Swagger, migracje + seed przy starcie
  Controllers/               # cienkie: żądanie → serwis → kod HTTP
  Services/                  # logika biznesowa (NovelService, AuthService, CommentService, ...)
  Domain/Policies/           # czyste reguły bez bazy: SlugGenerator, CatalogQueryPolicy, UsernamePolicy,
                             #   EmailPolicy, PasswordPolicy, LoginLockoutPolicy, RatingPolicy, CommentPolicy,
                             #   ReadingProgressRule, ViewerKeyPolicy, RatingMath
  Domain/DomainExceptions.cs # wyjątki domenowe → ProblemDetails (Infrastructure/DomainExceptionHandler.cs)
  Dtos/                      # wszystkie odpowiedzi API to DTO, nigdy encje
  models/                    # encje EF: User, Novel, Chapter, Genre, Comment, Rating, Bookmark, NovelView
  data/ApplicationDBContext.cs
  Migrations/
  Seed/DbSeeder.cs, SeedData/
tools/WlImporter/            # konsolowy importer z Wolnych Lektur
client/src/
  api/                       # client.js (fetch + JWT + ApiError), index.js (endpointy), viewer.js
  stores/                    # Pinia: auth, theme, readerSettings, toast
  components/ui/             # BaseButton, BaseInput, BaseTag, BaseDrawer, BasePagination, StarRating, ...
  components/layout/         # AppHeader, SearchBox, MobileTabBar, AppFooter, ToastHost, AuthCard
  components/novel|comments|reader/
  views/                     # Home, Catalog, Novel, Chapter, Login, Register, Library, Profile, Privacy, NotFound
  styles/_tokens.scss        # jedyne źródło kolorów, odstępów, promieni, cieni i fontów (motywy dark/light)
  utils/                     # format.js (daty, liczby, odmiana), validation.js (lustro polityk z backendu)
```

## API

Trasy pod `/api`; ✱ oznacza wymagany token (`Authorization: Bearer <token>`).

| Metoda | Trasa | Opis |
|---|---|---|
| POST | `/auth/register`, `/auth/login` | zwraca `{ token, expiresAt, user }` |
| GET ✱ | `/auth/me` | bieżący użytkownik |
| GET | `/novels?q=&genres=&status=&sort=&page=&pageSize=` | katalog |
| GET | `/novels/featured`, `/novels/recently-updated`, `/novels/top-rated`, `/novels/suggest?q=` | listy na stronę główną i podpowiedzi |
| GET | `/novels/{slug}` | szczegóły (z `reading` i `rating.myRating` dla zalogowanego) |
| GET | `/novels/{slug}/chapters/{number}` | rozdział z numerami poprzedniego i następnego |
| POST | `/novels/{slug}/views` | zliczenie wyświetlenia (nagłówek `X-Viewer-Id` dla anonimowych) |
| PUT/DELETE ✱ | `/novels/{slug}/rating` | `{ value }` |
| GET | `/novels/{slug}/comments?chapter=&page=` | wątki komentarzy |
| POST ✱ | `/novels/{slug}/comments` | `{ content, parentId?, chapterNumber? }` |
| PUT/DELETE ✱ | `/comments/{id}` | edycja i usunięcie |
| GET ✱ | `/me/library`, `/me/profile` | biblioteka, profil |
| PUT/DELETE ✱ | `/me/library/{slug}` | dodanie i usunięcie z biblioteki |
| PUT ✱ | `/me/progress/{slug}` | `{ chapterNumber }` |
| GET | `/genres` | gatunki z liczbą powieści |

Błędy mają format `ProblemDetails` z polskim `detail`. Błędy walidacji i konfliktu zawierają dodatkowo `errors: { pole: [komunikaty] }`.

## Specyfikacja (reguły biznesowe)

Czas: logika bierze bieżący czas wyłącznie z wstrzykiwanego `TimeProvider`, nigdy z `DateTime.UtcNow`. Wszystkie daty są w UTC, a „doba” oznacza dobę kalendarzową UTC.

### Konta i logowanie
- **Nazwa użytkownika**: 3–20 znaków, tylko `[A-Za-z0-9_]` (bez polskich znaków). Musi być unikalna bez względu na wielkość liter (`Marek` = `marek`). Spacje na brzegach są obcinane.
- **E-mail**: przycinany i zapisywany małymi literami, maks. 254 znaki, format `x@y.z`, unikalny.
- **Hasło**: 8–128 znaków, w tym co najmniej jedna litera i jedna cyfra.
- **Rejestracja**:
  - zwraca **201** i od razu loguje;
  - błędy walidacji zwracają **400** z błędami wszystkich pól naraz;
  - zajęta nazwa lub e-mail zwraca **409**.
- **Logowanie**:
  - login to nazwa użytkownika albo e-mail; jeśli zawiera `@`, jest traktowany jako e-mail;
  - przy każdym niepowodzeniu odpowiedź to **401** z tym samym komunikatem „Nieprawidłowy login lub hasło.”;
  - konto systemowe nie może się zalogować.
- **Blokada**:
  - 5. kolejne błędne hasło blokuje konto na 15 minut; ta 5. próba nadal zwraca **401**;
  - w czasie blokady każda próba, także z poprawnym hasłem, zwraca **423**;
  - blokada działa, dopóki `LockoutEnd > teraz`;
  - udane logowanie zeruje licznik; po założeniu blokady licznik startuje od zera.
- **Token JWT**:
  - ważny 7 dni, bez odświeżania;
  - po wygaśnięciu albo przy 401 frontend czyści sesję i przekierowuje na `/login?redirect=…`;
  - token przechowujemy w `localStorage`, co jest świadomym kompromisem: jest podatny na XSS, ale w projekcie studenckim to akceptowalne.

### Oceny
- Liczba całkowita **1–5**. Wartości 0, 6 i brak wartości zwracają **400**.
- Wymagają logowania. Jedna ocena na parę użytkownik + powieść: `PUT` tworzy albo nadpisuje, `DELETE` usuwa i jest idempotentny.
- Autor nie może ocenić własnej powieści (**403**).
- Średnia jest zaokrąglana do 1 miejsca po przecinku (połówki w górę). Przy braku ocen średnia to `null`, nie `0`.
- Ranking „Najwyżej oceniane” obejmuje tylko powieści z **co najmniej 3** ocenami.

### Komentarze
- Komentarz jest przypisany do powieści albo do konkretnego rozdziału (`chapterNumber`). To dwie osobne listy.
- **Wątki** mają jeden poziom:
  - odpowiedź na komentarz główny trafia do jego wątku;
  - odpowiedź na odpowiedź też trafia do wątku komentarza głównego i dostaje oznaczenie `@nazwa` (`replyToUsername`).
- **Treść**: po przycięciu białych znaków 1–2000 znaków; pusta albo zbyt długa zwraca **400**.
- **Edycja**: tylko autor i tylko przez **15 minut** od dodania (włącznie z 15:00). Po tym czasie odpowiedź to **403**. Edytowany komentarz dostaje `editedAt`.
- **Usuwanie**:
  - autor może usunąć komentarz w dowolnym momencie (miękkie usunięcie), a cudzy komentarz zwraca **403**;
  - usunięty komentarz główny z widocznymi odpowiedziami zostaje jako „[komentarz usunięty]” (bez autora);
  - usunięty komentarz bez odpowiedzi, a także usunięta odpowiedź, znikają z listy;
  - edycja ani usunięcie już usuniętego komentarza nie są możliwe (**404**).
- **Odpowiedzi**: nie można odpowiedzieć na usunięty komentarz ani na komentarz z innego kontekstu, czyli innej powieści lub innego rozdziału (**404**).
- **Limit**: maks. **5 żądań utworzenia komentarza na minutę** na użytkownika (stałe okno, odrzucone żądania też się liczą), potem **429**.
- **Kolejność**: wątki od najnowszych, stronicowanie po **20**; odpowiedzi chronologicznie.

### Biblioteka i postęp czytania
- **Biblioteka**: dodanie (`PUT`) i usunięcie (`DELETE`) są idempotentne. Usunięcie z biblioteki zachowuje postęp.
- **Postęp**:
  - zapisuje się po otwarciu rozdziału przez zalogowanego użytkownika, także dla powieści spoza biblioteki;
  - zmienia się **tylko gdy numer rozdziału jest większy** od dotychczasowego; mniejszy albo równy go nie zmienia;
  - numer < 1 zwraca **400**, a nieistniejący rozdział **404**.
- Lista biblioteki i sekcja „Czytaj dalej” pokazują tylko powieści z biblioteki, posortowane po ostatniej aktywności.

### Wyświetlenia
- Wyświetlenie liczy się **raz na widza, na powieść, na dobę UTC**:
  - zalogowany widz jest rozpoznawany po koncie (`u:{id}`);
  - anonimowy po nagłówku `X-Viewer-Id` (`a:{id}`), który musi mieć 8–64 znaki `[A-Za-z0-9-]`;
  - przy braku albo złym formacie nagłówka wyświetlenie nie jest liczone.
- Sekcja „Na czasie” pokazuje 5 powieści z największą liczbą wyświetleń z **7 ostatnich dni** (dziś i 6 dni wstecz). Remisy rozstrzyga łączna liczba wyświetleń, a potem tytuł.

### Katalog
- `q` szuka w tytule i autorze (bez rozróżniania wielkości liter). Po przycięciu musi mieć co najmniej 2 znaki; krótsze jest ignorowane.
- `genres` to slugi oddzielone przecinkami; powieść musi mieć **wszystkie** wybrane gatunki. Nieznany slug daje pusty wynik.
- `status`: `ongoing`, `completed` albo `hiatus`; inna wartość zwraca **400**.
- `sort`: `updated` (domyślnie), `popular`, `rating`, `title` albo `newest`; inna wartość zwraca **400**.
- `page` ≥ 1, a `pageSize` musi mieścić się w zakresie 1–100 (domyślnie 24); wartości spoza zakresu zwracają **400**.
- Podpowiedzi zwracają maks. 5 wyników, gdy zapytanie ma co najmniej 2 znaki.

### Slugi
- Małe litery ASCII i cyfry oddzielone pojedynczym `-`.
- Polskie znaki są transliterowane (`ł→l`, `ą→a`, …), apostrofy usuwane, a każdy inny znak działa jak separator.
- Maks. 100 znaków. Pusty wynik zamienia się na `novel`, a kolizja dostaje kolejną wolną końcówkę `-2`, `-3` itd.

### Ustawienia czytnika (frontend, `stores/readerSettings.js`)
- **Czcionka**: 14–28 px co 2 px, domyślnie 18.
- **Szerokość tekstu**: `narrow`, `medium` (domyślna) albo `wide`.
- **Interlinia**: 1.4, 1.6 (domyślna) albo 1.8.
- **Krój**: `serif` (domyślny) albo `sans`.
- **Motyw**: `light`, `dark` albo `sepia`; `null` oznacza zgodny z motywem strony.
- Ustawienia zapisują się w `localStorage`. Każda nieprawidłowa wartość wczytana z pamięci wraca do domyślnej (`sanitizeSettings`).
- W czytniku strzałki ←/→ przechodzą między rozdziałami. Na pierwszym i ostatnim rozdziale przyciski są nieaktywne, a nie ukryte.

### Motyw strony
- Wybór użytkownika jest zapisany w `localStorage`. Bez niego obowiązuje ustawienie systemu (`prefers-color-scheme`), a gdy go brak, motyw ciemny.

## Zasady

- **Nie pisz testów.** Nie twórz testów jednostkowych, integracyjnych ani e2e, nie zakładaj projektów testowych i nie dodawaj frameworków testowych (xUnit, NUnit, Vitest, Playwright itp.). Testy użytkownik pisze sam w osobnym etapie.
- **Bez atrybucji Claude** w commitach i PR: nie dodawaj `Co-Authored-By` ani „Generated with Claude Code”.
- Logika biznesowa trafia do `Services/` i `Domain/Policies/`, a nie do kontrolerów. Błędy domenowe zgłaszamy wyjątkami z `Domain/DomainExceptions.cs`, nie przez `null` ani gołe `BadRequest`.
- Czas zawsze bierzemy z `TimeProvider`. API zwraca wyłącznie DTO.
- Kolory, odstępy i fonty bierzemy z `styles/_tokens.scss`, nie wpisujemy ich na sztywno w komponentach. Na frontendzie do API odwołujemy się tylko przez `src/api/`.
- Nie commitujemy `bin/`, `obj/`, `node_modules/`, `dist/`, `.env` ani haseł.
- Kod i identyfikatory piszemy po angielsku, a interfejs i dokumentację po polsku.

## Znane ograniczenia

- Wszystkie powieści należą do konta systemowego, więc regułę „autor nie ocenia własnej powieści” da się wywołać tylko w testach.
- Pole `Comment.ImageUrl` oraz `User.ProfileImageUrl` istnieją w modelu, ale nie są używane (upload plików jest poza zakresem).
- Limit komentarzy korzysta z zegara systemowego, a nie z `TimeProvider`.
