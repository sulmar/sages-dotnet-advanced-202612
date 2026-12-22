# 01. Przepływ warstwowy

## Stan początkowy

Przed CQRS jeden `ReportService` obsługuje wszystkie operacje na raportach: generowanie, aktualizację, usuwanie i odczyt. Ten sam model i te same metody służą do zapisu i do odczytu.

```mermaid
flowchart TD
    Client["Client"]
    Controller["ReportsController"]
    Service["ReportService"]
    Ops["GenerateAsync()<br/>UpdateAsync()<br/>DeleteAsync()<br/>GetByIdAsync()<br/>GetAllAsync()"]
    Repo["ReportRepository"]
    DB[("Database")]

    Client --> Controller
    Controller --> Service
    Service --> Repo
    Repo --> DB
    Service -. "operacje" .-> Ops

    style Service fill:#fde68a,stroke:#d6b656
    style Client fill:#e3f2fd,stroke:#b0c4de
    style Controller fill:#e3f2fd,stroke:#b0c4de
    style Repo fill:#e3f2fd,stroke:#b0c4de
    style Ops fill:#e3f2fd,stroke:#b0c4de
    style DB fill:#e0d7ff,stroke:#b9a8e8
```

## Przepływ

1. **Client** wysyła żądanie HTTP do `ReportsController`.
2. **ReportsController** deleguje obsługę do `ReportService`.
3. **ReportService** wykonuje operacje (`GenerateAsync`, `UpdateAsync`, `DeleteAsync`, `GetByIdAsync`, `GetAllAsync`) i korzysta z `ReportRepository`.
4. **ReportRepository** odczytuje i zapisuje dane w **Database**.
