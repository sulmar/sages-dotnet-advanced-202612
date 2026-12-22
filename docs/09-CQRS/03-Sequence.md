# 03. Sekwencja komenda i zapytanie

## Wymaganie biznesowe

Chcemy zobaczyć, w jakiej kolejności wywołania przechodzą przez API, handler i bazę, zarówno dla zapisu, jak i odczytu.

```mermaid
sequenceDiagram
    actor C as Client
    participant API as REST API
    participant CH as Command Handler
    participant QH as Query Handler
    participant DB as Database

    rect rgb(255,235,210)
        Note over C,DB: COMMAND
        C->>API: POST /reports
        API->>CH: GenerateReportCommand
        CH->>CH: Wygeneruj raport AI
        CH->>DB: INSERT Report
        DB-->>CH: ReportId
        CH-->>API: ReportId
        API-->>C: 201 Created
    end

    rect rgb(215,235,255)
        Note over C,DB: QUERY
        C->>API: GET /reports/42
        API->>QH: GetReportQuery
        QH->>DB: SELECT Report
        DB-->>QH: Report
        QH-->>API: ReportDto
        API-->>C: 200 OK
    end
```

## Przepływ

**COMMAND (pomarańczowy blok)**

1. Klient wysyła `POST /reports` do **REST API**.
2. API przekazuje `GenerateReportCommand` do **Command Handler**.
3. Command Handler generuje raport AI i zapisuje go w bazie (`INSERT Report`).
4. Baza zwraca `ReportId`, który wraca do klienta jako `201 Created`.

**QUERY (niebieski blok)**

1. Klient wysyła `GET /reports/42` do **REST API**.
2. API przekazuje `GetReportQuery` do **Query Handler**.
3. Query Handler odczytuje raport (`SELECT Report`) i zwraca `ReportDto`.
4. Klient dostaje `200 OK` z danymi.
