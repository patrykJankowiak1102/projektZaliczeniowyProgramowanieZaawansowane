# Elektroniczny system zarządzania dokumentacją

## Wymagania

- .NET SDK 8.0
- SQLite

## Uruchomienie

1. Przywróć narzędzia lokalne:

```bash
dotnet tool restore
```

2. Przywróć pakiety i zbuduj projekt:

```bash
dotnet restore
dotnet build
```

3. Zastosuj migrację do bazy danych:

```bash
dotnet tool run dotnet-ef database update
```

4. Uruchom aplikację:

```bash
dotnet run
```

Aplikacja startuje na adresach z `Properties/launchSettings.json`.

## Konta testowe

- Admin: `admin@local` / `Admin123!`
- Employee: `employee1@local` / `Employee123!`
- Employee: `employee2@local` / `Employee123!`

## Architektura

- `Controllers/` — warstwa MVC
- `Services/Interfaces`, `Services/Implementations` — logika biznesowa
- `Repositories/Interfaces`, `Repositories/Implementations` — dostęp do danych
- `Data/` — `ApplicationDbContext`, seed danych
- `Models/Entities` — encje domenowe
- `Models/ViewModels` — modele widoków/DTO
- `Views/` — Razor Views

## Funkcje

- Zarządzanie dokumentami: Create/Edit/Delete/List/Details
- Filtrowanie wielokryterialne, sortowanie, paginacja
- Tworzenie i zarządzanie sprawami
- Przypisanie dokumentu do sprawy i pracownika
- Zarządzanie pracownikami (dodawanie + konta Identity Employee)
- Zarządzanie nadawcami (dodawanie + lista)
- Oznaczanie dokumentu jako załatwiony
- Raporty dokumentów załatwionych i niezałatwionych
- Dashboard statystyk EF Core (grupowanie i agregacje)
- Identity + role (`Admin`, `Employee`) + autoryzacja polityką
- Walidacje DataAnnotations + walidacje biznesowe w serwisach
- Anti-forgery tokeny i komunikaty `TempData`
