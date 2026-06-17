# 🌿 FloraManager 

**System zarządzania domową kolekcją roślin doniczkowych i śledzenia ich rozwoju**

## 🧠 Cel projektu
Celem projektu jest zaprojektowanie i wdrożenie nowoczesnej aplikacji webowej wspierającej użytkownika w codziennej opiece nad roślinami domowymi. Aplikacja została zaprojektowana w sposób modularny, czytelny i zgodny z dobrymi praktykami programowania w ASP.NET Core (wzorzec MVC/API, wstrzykiwanie zależności, Entity Framework Core).

System umożliwia:

- zarządzanie roślinami (gatunek, wymagania, historia),

- rejestrację zdarzeń pielęgnacyjnych (np. podlewanie, nawożenie, przesadzanie, przycinanie),

- przypisywanie zadań pielęgnacyjnych konkretnym użytkownikom (np. domownikom),

- prowadzenie notatek obserwacyjnych do poszczególnych roślin,

- generowanie raportów PDF (np. karta rośliny, harmonogram pielęgnacji),

- dodawanie zdjęć roślin i dokumentów (paszportu).

## 🧑‍🤝‍🧑 Zespół
- **Zespół:** 2 osoby
- **Repozytorium:** Projekt rozwijany przy użyciu systemu kontroli wersji Git.

## ✅ Wymagania funkcjonalne

| Moduł | Wymagania | Status Realizacji |
| :--- | :--- | :--- |
| 🔐 Uwierzytelnianie | Rejestracja, logowanie (ASP.NET Identity), role: Admin, Opiekun, Gość | ✅ **Ukończone** |
| 🌱 Rośliny | CRUD roślin, wyszukiwanie, lista zadań i historii pielęgnacji | ✅ **Ukończone** |
| 🪪 Paszport/Karta | CRUD karty, dodawanie danych (gatunek, lokalizacja, wymagania), upload zdjęcia oraz paszportu | ✅ **Ukończone** |
| 📅 Zdarzenia pielęgnacyjne | Rejestracja zdarzeń, statusy (zaplanowane/w trakcie/wykonane), przypisywanie opiekuna | ⚠️ **Częściowo ukończone** (brak możliwości filtrowania zadań) |
| 🌿 Zabiegi | Lista typów zabiegów: opis + szacunkowy czas wykonania | ✅ **Ukończone** |
| 💧 Środki pielęgnacyjne | Wybór preparatów z katalogu, dawkowanie, koszt | ✅ **Ukończone** |
| 📝 Notatki obserwacyjne | Notatki wewnętrzne dotyczące stanu rośliny (tempo wzrostu, choroby) | ❌ **Nie ukończone** (tylko model bazy danych) |
| 📦 Katalog preparatów | CRUD nawozów i środków pielęgnacyjnych dla Admina | ✅ **Ukończone** |
| 📈 Raporty | Historia zabiegów / harmonogram pielęgnacji + eksport do PDF | ✅ **Ukończone** |

## ✅ Pozostałe wymagania techniczne

### 🧩 1. Indeksy – optymalizacja zapytań (✅ Ukończone)
Zidentyfikowano najczęściej wykonywane zapytania SELECT (wyszukiwanie po nazwie, filtrowanie po dacie). Dodano indeksy nieklastrowane. Generowany jest raport podsumowujący.
📎 *Zaimplementowano w: `IndexesReport.cs`*

### 📡 2. SQL Profiler – nasłuch endpointu (✅ Ukończone)
Zaimplementowano logowanie i przechwytywanie zapytań (sp_executesql) dla kluczowych endpointów w celu monitorowania wydajności bazy danych.
📎 *Zaimplementowano w: `SqlProfilerReport.cs`*

### ⚙️ 3. GitHub Actions – CI/CD (✅ Ukończone)
W repozytorium jest skonfigurowany workflow GitHub Actions (build, test, docker). 
📎 *Plik `dotnet-ci.yml` znajduje się w strukturze projektu.*

### 📝 4. Logowanie błędów – NLog (✅ Ukończone)
Skonfigurowano NLog do logowania zdarzeń z kontrolerów i serwisów z wykorzystaniem mechanizmu Dependency Injection (`ILogger<T>`).
📎 *Zaimplementowano w: `nlog.config`, `Program.cs`*

### 📤 5. BackgroundService – raport e-mail (✅ Ukończone)
Zaimplementowano usługę działającą w tle, generującą codzienne raporty zadań i wysyłającą je na adres e-mail za pomocą protokołu SMTP.
📎 *Zaimplementowano w: `UpcomingTasksReportBackgroundService.cs`*

### 🚀 6. NBomber – testy wydajności (✅ Ukończone)
Zdefiniowano scenariusz obciążeniowy (50 równoległych użytkowników) dla endpointu `/api/plants`. Wygenerowano raporty.
📎 *Zaimplementowano w: `FloraManager.PerformanceTests`*

---

### 🛠️ Wykorzystane technologie
- **ASP.NET Core 10**
- **EF Core** – Code First + SQL Server
- **Identity** – autoryzacja i role
- **Mapperly** – automatyczne mapowanie DTO ↔ Encje
- **QuestPDF** – generowanie dokumentów PDF
- **NBomber** – testy wydajnościowe
- **xUnit / Moq** – testy jednostkowe

---

## ⚙️ Uruchomienie lokalne

### 1. Uruchomienie bazy danych (Docker)

Projekt wykorzystuje **MS SQL Server** uruchamiany w kontenerze Docker.  
Upewnij się, że masz zainstalowanego **Docker Desktop**, a następnie uruchom:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=FloraAdmin!2026" -p 1433:1433 --name flora-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

---

### 2. Uruchomienie aplikacji

Upewnij się, że kontener `flora-sql` działa w Docker Desktop, następnie:

```bash
# Utwórz tabele w bazie
dotnet ef database update

# Uruchom aplikację
dotnet run
```

---

## 🔐 Dane do logowania (Seed Data)

Aplikacja automatycznie tworzy domyślnych użytkowników.

| Rola    | Login (e-mail)               | Hasło        |
| :------ | :--------------------------- | :----------- |
| Admin   | admin@floramanager.pl        | `Admin123!`  |
| Opiekun | opiekun@floramanager.pl      | `Opiekun123!`|
| Gość    | gosc@floramanager.pl         | `Gosc123!`   |

> Dostępne role w systemie: **Admin**, **Opiekun**, **Gość**.