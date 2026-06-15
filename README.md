# 🌿 FloraManager 

**System zarządzania domową kolekcją roślin doniczkowych i śledzenia ich rozwoju**


## 🧠 Cel projektu
Celem projektu jest zaprojektowanie i wdrożenie nowoczesnej aplikacji webowej wspierającej użytkownika w codziennej opiece nad roślinami domowymi. System umożliwia:

- zarządzanie roślinami (gatunek, wymagania, historia),

- rejestrację zdarzeń pielęgnacyjnych (podlewanie, nawożenie, przesadzanie, przycinanie),

- przypisywanie zadań pielęgnacyjnych konkretnym użytkownikom (np. domownikom),

- prowadzenie notatek obserwacyjnych do poszczególnych roślin,

- dodawanie notatek o stanie roślin i ich rozwoju,

- generowanie raportów PDF (np. karta rośliny, harmonogram pielęgnacji),

- dodawanie zdjęć roślin i dokumentów (np. etykieta ze sklepu, faktura zakupu),

- filtrowanie i raportowanie wykonanych czynności pielęgnacyjnych.

Aplikacja została zaprojektowana w sposób modularny, czytelny i zgodny z dobrymi praktykami programowania w ASP.NET Core.

## 🧑‍🤝‍🧑 Zespół
- **Zespół:** 2 osoby
- **Repozytorium:** Projekt rozwijany przy użyciu systemu kontroli wersji Git (GitHub) z zachowaniem pełnej historii commitów.

## ✅ Wymagania funkcjonalne
| Moduł | Wymagania |
| :--- | :--- |
| 🔐 Uwierzytelnianie | Rejestracja, logowanie (ASP.NET Identity), role: Admin (właściciel), Opiekun (np. inny członek rodziny, sąsiad), Gość (osoba odwiedzająca) |
| 🌱 Rośliny | CRUD roślin, wyszukiwanie (po nazwie zwyczajowej / łacińskiej, gatunku lub lokalizacji), lista aktywnych zadań i historii pielęgnacji dla każdej rośliny |
| 🪪 Paszport/Karta | CRUD szczegółowej karty rośliny, Dodawanie danych takich jak: nazwa, gatunek, data zakupu, lokalizacja w domu, wymagania świetlne i wodne, stan zdrowia, upload zdjęcia rośliny, dokumentacji pielęgnacyjnej lub etykiety (np. ze sklepu) | 
| 📅 Zdarzenia pielęgnacyjne | Rejestracja zdarzeń, statusy (zaplanowane / w trakcie / wykonane / pominięte), przypisywanie opiekuna |
| 🌿 Zabiegi | Lista typów zabiegów: opis + szacunkowy czas wykonania (podlewanie, nawożenie, przesadzanie, oprysk, przycinanie) |
| 💧 Środki pielęgnacyjne / preparaty | Wybór preparatów z katalogu (nawozy, środki ochrony), dawkowanie, ilość, koszt |
| 📝 Notatki obserwacyjne | Notatki wewnętrzne dotyczące stanu rośliny ( tempo wzrostu, pojawienie się nowych liści, objawy chorób) |
| 📦 Katalog preparatów | CRUD nawozów i środków pielęgnacyjnych, tylko dla Admin |
| 📈 Raporty | Historia zabiegów dla danej rośliny / opiekuna / miesiąca + eksport do PDF |

## ✅ Pozostałe wymagania

### 🧩 1. Indeksy – optymalizacja zapytań

W projekcie zostaną zidentyfikowane najczęściej wykonywane zapytania SELECT, np.:

- wyszukiwanie rośliny po nazwie, 

- filtrowanie zadań po dacie,

- pobieranie historii pielęgnacji dla konkretnej rośliny.

Dla wybranych kolumn zostaną dodane indeksy nieklastrowane.
W raporcie zostanie przedstawiona analiza wydajności przed i po dodaniu indeksu, wraz ze zrzutami planu zapytania oraz krótkim porównaniem kosztu wykonania.

📎 Plik: raport-indeksy.pdf

---

### 📡 2. SQL Profiler – nasłuch endpointu

Zostanie uruchomione logowanie zapytań SQL lub SQL Server Profiler dla wybranego endpointu API, np.:

- GET /api/plants/today

- GET /api/tasks/upcoming

Celem jest pokazanie, jakie zapytania są wykonywane podczas działania aplikacji i jak backend komunikuje się z bazą danych.

📎 Plik: raport-sql-profiler.pdf

---

### ⚙️ 3. GitHub Actions – CI/CD
W repozytorium zostanie skonfigurowany workflow GitHub Actions zawierający:

- dotnet build,

- dotnet test,

- opcjonalnie budowanie obrazu Docker,

- opcjonalnie publikację obrazu do DockerHub.

📎 Plik: dotnet-ci.yml

**Jak działa pipeline CI/CD**

Workflow uruchamiany jest przy każdym push i pull_request na gałąź main.

1. **Build** – kompiluje rozwiązanie (dotnet build --configuration Release).
2. **Test** – uruchamia testy jednostkowe (dotnet test --no-build).
3. **(Opcjonalnie) Docker** – buduje obraz i pushuje go na DockerHub przy użyciu sekretów repozytorium DOCKER_USERNAME / DOCKER_TOKEN.


---

### 📝 4. Logowanie błędów – NLog
W aplikacji zostanie skonfigurowany system logowania NLog, który będzie:

- zapisywał błędy do pliku,

- rejestrował wyjątki z kontrolerów i serwisów,

- wspierał logowanie poprzez ILogger<T> i Dependency Injection.

---

### 📤 5. BackgroundService – raport e-mail
W projekcie zostanie zaimplementowana usługa w tle BackgroundService, która:

- raz dziennie generuje raport z zadań pielęgnacyjnych na kolejny dzień,

- zapisuje raport jako PDF,

- wysyła go e-mailem do właściciela aplikacji.

📎 Plik: raport-nadchodzace-zadania.pdf

📎 Klasa: UpcomingTasksReportBackgroundService.cs

---

### 🚀 6. NBomber – testy wydajności
Zostanie dodany endpoint API przeznaczony do testów wydajnościowych, np.:

- GET /api/plants/active

- GET /api/tasks/search?query=...

Endpoint zwraca realistyczne dane z bazy, np. listę aktywnych roślin, ich stan oraz zadania pielęgnacyjne.
Następnie zostanie skonfigurowany NBomber do wykonania testu z:

- 50 równoległymi użytkownikami,

- 100 żądaniami.

Wyniki zostaną zapisane w raporcie PDF.

📎 Plik: nbomber-report.pdf

📎 Kod testu: PerformanceTests/PlantsLoadTest.cs

📎 Kod endpointu: Controllers/PlantsController.cs

---

### 🛠️ Wymagania techniczne

- **ASP.NET Core 10**

- **EF Core** – Code First + migracje, SQL Server

- **Identity** – logowanie, role, autoryzacja

- **Mapperly** – mapowanie DTO ↔ encje

- **Dependency Injection** – serwisy biznesowe

- **OpenAPI** – dokumentacja API

- **Upload plików** – zdjęcia roślin w /wwwroot/uploads

- **PDF** – generowanie raportów

- **Frontend** – Razor Pages + Bootstrap lub SPA

- **Testy** – testy jednostkowe w xUnit / NUnit

---

### 🗂️ Struktura projektu

```text
/FloraManager
├── Controllers/
├── DTOs/
├── Models/
├── Services/
├── Mappers/
├── Views/
├── wwwroot/
│   └── uploads/
├── Data/
├── Tests/
├── Program.cs
```

## ⚙️ Uruchomienie lokalne

### 1. Uruchomienie bazy danych (Docker)

Projekt wykorzystuje **MS SQL Server** uruchamiany w kontenerze Docker.  
Upewnij się, że masz zainstalowanego **Docker Desktop**, a następnie uruchom:

```bash
docker run \
  -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=FloraAdmin!2026" \
  -p 1433:1433 \
  --name flora-sql \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

---

### 2. Konfiguracja Connection String i Seed Data (User Secrets)

Aplikacja nie przechowuje haseł w plikach konfiguracyjnych.  
Skonfiguruj wpisy lokalnie, wykonując poniższe komendy **w folderze projektu**:

```bash
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost,1433;Database=FloraManagerDb;User Id=sa;Password=FloraAdmin!2026;TrustServerCertificate=True;MultipleActiveResultSets=true"

dotnet user-secrets set "SeedData:AdminPassword"   "Admin123!"
dotnet user-secrets set "SeedData:OpiekunPassword" "Opiekun123!"
dotnet user-secrets set "SeedData:GoscPassword"    "Gosc123!"
```

---

### 3. Uruchomienie aplikacji

Upewnij się, że kontener `flora-sql` działa w Docker Desktop, następnie:

```bash
# Utwórz tabele w bazie
dotnet ef database update

# Uruchom aplikację
dotnet run
```

---

## 🔐 Dane do logowania (Seed Data)

Aplikacja automatycznie tworzy domyślnych użytkowników przy pierwszym uruchomieniu,  
korzystając z haseł ustawionych w User Secrets.

| Rola    | Login (e-mail)               | Hasło        |
| :------ | :--------------------------- | :----------- |
| Admin   | admin@floramanager.pl        | `Admin123!`  |
| Opiekun | opiekun@floramanager.pl      | `Opiekun123!`|
| Gość    | gosc@floramanager.pl         | `Gosc123!`   |

> Dostępne role w systemie: **Admin**, **Opiekun**, **Gość**.