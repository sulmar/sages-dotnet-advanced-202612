# 05. Testy integracyjne

## Wymaganie biznesowe

Chcemy sprawdzić, że endpoint `/api/sessions` zwraca tę samą sesję dla obu wywołań w jednym żądaniu, i że zmiana czasu życia w rejestracji faktycznie zmienia wynik. Test ma działać na prawdziwym pipeline ASP.NET, bez ręcznego uruchamiania serwera.

## Stan początkowy

API rejestruje `AgentSession` jako scoped:

```csharp
builder.Services.AddScoped<AgentSession>();

app.MapGet("/api/sessions", (AgentSession session1, AgentSession session2) =>
    Results.Ok(new SessionReponse(session1.Id, session2.Id)));
```

## Test całej aplikacji

`WebApplicationFactory<Program>` uruchamia aplikację w pamięci:

```csharp
using var factory = new WebApplicationFactory<Program>();
using var client = factory.CreateClient();

var result = await client.GetFromJsonAsync<SessionReponse>("/api/sessions");

Assert.Equal(result.Session1, result.Session2);
```

Dwa parametry `AgentSession` w jednym żądaniu dostają ten sam obiekt, bo pochodzą z jednego scope.

## Nadpisanie rejestracji w teście

Test `GetSessions_WhenSingleton_ShouldReturnOk` zmienia czas życia bez ruszania kodu produkcyjnego:

```csharp
using var factory = new WebApplicationFactory<Program>()
    .WithWebHostBuilder(builder =>
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<AgentSession>();
            services.AddSingleton<AgentSession>();
        });
    });
```

- `ConfigureTestServices` uruchamia się po rejestracjach z `Program.cs`, więc ma ostatnie słowo.
- `RemoveAll<T>()` usuwa wcześniejsze rejestracje, żeby nie było dwóch sprzecznych definicji.

## Diagram

![WebApplicationFactory: nadpisanie rejestracji](Diagrams/05-integration-tests.svg)

`ConfigureTestServices` nadpisuje rejestrację z `Program.cs` tylko w teście, a aplikacja działa w pamięci.

## Podsumowanie

Testy integracyjne sprawdzają kontener w tej samej konfiguracji, co produkcja. Nadpisywanie usług w `ConfigureTestServices` pozwala przetestować alternatywne scenariusze bez duplikowania `Program.cs`.
