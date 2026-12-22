# 02. Podział na komendy i zapytania

## Wymaganie biznesowe

Generowanie raportu zmienia stan i wymaga logiki domenowej. Pobieranie raportu tylko czyta dane i ma zwracać płaski DTO. Oba przypadki nie muszą dzielić jednego serwisu.

```mermaid
flowchart TD
    A["Client"] --> B["REST API"]

    B -->|"POST /reports"| C["GenerateReportCommand"]
    B -->|"GET /reports/{id}"| D["GetReportQuery"]

    C --> E["GenerateReportCommandHandler"]
    D --> F["GetReportQueryHandler"]

    E --> G["Domain Model"]
    F --> H["Read Model / DTO"]

    G -->|"Write"| I[("Database")]
    H -->|"Read"| I

    style C fill:#fed7aa,color:#000
    style E fill:#fed7aa,color:#000
    style G fill:#fed7aa,color:#000

    style D fill:#bfdbfe,color:#000
    style F fill:#bfdbfe,color:#000
    style H fill:#bfdbfe,color:#000

    style I fill:#ddd6fe,color:#000
```

## Przepływ

**Strona zapisu (pomarańczowa)**

1. `POST /reports` trafia z **REST API** do `GenerateReportCommand`.
2. **GenerateReportCommandHandler** obsługuje komendę i pracuje na **Domain Model**.
3. **Domain Model** zapisuje zmiany w **Database**.

**Strona odczytu (niebieska)**

1. `GET /reports/{id}` trafia z **REST API** do `GetReportQuery`.
2. **GetReportQueryHandler** obsługuje zapytanie i zwraca **Read Model / DTO**.
3. **Read Model / DTO** odczytuje dane z **Database**.

Oba kanały korzystają z tej samej bazy danych, ale każdy używa innego modelu: domenowego do zapisu, a spłaszczonego DTO do odczytu.
