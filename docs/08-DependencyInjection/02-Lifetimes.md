# 02. Cykl życia usług

## Wymaganie biznesowe

Każda sesja agenta ma mieć własny identyfikator. W obrębie jednego żądania (albo jednej sesji) ten sam obiekt ma być jednak współdzielony, żeby agenci widzieli ten sam kontekst.

## Stan początkowy

Bez świadomego wyboru czasu życia nie wiadomo, czy dwa miejsca w kodzie dostaną ten sam obiekt, czy dwa różne.

## Trzy czasy życia

| Rejestracja | Znaczenie | Przykład |
| --- | --- | --- |
| `AddTransient<T>()` | nowa instancja za każdym razem | `Id` różne przy każdym pobraniu |
| `AddScoped<T>()` | jedna instancja w obrębie scope | ta sama w scope, inna w nowym scope |
| `AddSingleton<T>()` | jedna instancja na całą aplikację | ta sama wszędzie |

Scope to osobny „zakres”, np. jedno żądanie HTTP albo jeden blok `using`:

```csharp
using var scope1 = provider.CreateScope();
using var scope2 = provider.CreateScope();

var s1 = scope1.ServiceProvider.GetRequiredService<AgentSession>();
var s2 = scope1.ServiceProvider.GetRequiredService<AgentSession>(); // ten sam obiekt co s1
var s3 = scope2.ServiceProvider.GetRequiredService<AgentSession>(); // inny obiekt
```

## Testy w repozytorium

`tests/AgentHub.Tests/ScopeTests.cs` sprawdza każdą z trzech rejestracji:

- `Scoped_RegisteredBySingleton_ShouldReturnSameInstanceWithApplication` – singleton zwraca tę samą instancję we wszystkich scope.
- `Scoped_RegisteredByTransient_ShouldReturnNotSameInstanceWithApplication` – transient daje nową instancję przy każdym pobraniu.
- `Scoped_RegisteredByScoped_ShouldReturnSameInstanceWithScope` – scoped jest współdzielony tylko w jednym scope.

## Pułapka: zależność dłuższego życia

Singleton nie może trzymać scoped ani transient, które mają żyć krócej. Taki obiekt zostanie „zamrożony” na czas życia aplikacji. Żeby wykryć ten błąd wcześniej, można włączyć walidację:

```csharp
var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});
```

Ta opcja wykrywa pobranie scoped usługi z korzenia kontenera.

## Diagram

![Czas życia: singleton i scope](Diagrams/02-lifetimes.svg)

Singleton jest jeden w całej aplikacji. Scoped jest wspólny w obrębie scope, a każdy nowy scope tworzy własny obiekt.

## Podsumowanie

Czas życia to decyzja o współdzieleniu stanu. Domyślnie wybieraj najkrótszy czas życia, który spełnia wymaganie, i uważaj na singletony trzymające zależności scoped.
