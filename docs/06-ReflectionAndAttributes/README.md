# Moduł: Reflection and Attributes

## Opis

Moduł pokazuje, jak program może poznać własne typy w czasie działania: opisać je, wykryć agentów znajdujących się w assembly, utworzyć ich instancje i odczytać ich metadane. Rozwijamy istniejącą aplikację **AgentHub**, bez prawdziwego modelu AI i bez zewnętrznych frameworków agentowych.

Całość kręci się wokół jednego scenariusza biznesowego: system zestawia analizy od kilku agentów (finansowego, ryzyka, technicznego) i przygotowuje raport. Refleksja pozwala dodać nowego agenta bez zmiany listy w kodzie.

## Cele modułu

Po zakończeniu modułu uczestnik potrafi:

- odczytać informacje o typie (`Type`, `GetType`, `typeof`) oraz jego członkach (`GetProperties`, `GetMethods`, `GetInterfaces`),
- wykryć typy implementujące kontrakt przez `Assembly.GetTypes()` i `IsAssignableFrom`, odrzucając typy abstrakcyjne i otwarte generyki,
- utworzyć instancje typów przez `Activator.CreateInstance` i `ConstructorInfo.Invoke`, świadomie wybierając konstruktor,
- zdefiniować własny atrybut z `AttributeUsage` i odczytać go przez `GetCustomAttribute<T>()`,
- odróżnić metadane typu od stanu instancji.

Lekcje 05–11 z zadania modułu (wybór agentów, wykrywanie narzędzi, analiza sygnatur, Function Calling, asynchroniczne narzędzia, wydajność refleksji, dynamiczne ładowanie) są opisane w [zadaniu modułu](https://github.com/sulmar/AgentHub.Training/blob/main/tasks/TASK-ReflectionAndAttributes.md). Materiały dla lekcji 05–11 są w przygotowaniu.

## Lekcje

| # | Lekcja | Mechanizmy | Status |
| --- | --- | --- | --- |
| 00 | [Wprowadzenie: refleksja w C# i .NET](00-Wprowadzenie.md) | `System.Reflection`, `Type`, `MemberInfo`, `Assembly`, zastosowania, dobre praktyki | materiał referencyjny |
| 01 | [Informacje o typach](01-TypeInformation.md) | `typeof`, `GetType`, `Type`, `GetProperties`, `GetMethods`, `GetInterfaces` | gotowa |
| 02 | [Automatyczne wykrywanie agentów](02-AgentDiscovery.md) | `Assembly.GetTypes`, `IsAssignableFrom`, `IsClass`, `IsAbstract`, `ContainsGenericParameters` | gotowa |
| 03 | [Dynamiczne tworzenie obiektów](03-Activation.md) | `Activator.CreateInstance`, `ConstructorInfo`, `Invoke` | gotowa |
| 04 | [Metadane agentów](04-Attributes.md) | `AttributeUsage`, `AgentAttribute`, `GetCustomAttribute` | gotowa |
| 05–11 | Wybór agentów, wykrywanie narzędzi, Function Calling, async, wydajność, pluginy | zob. zadanie modułu | w przygotowaniu |

Lekcje rozwijają się kolejno: każda korzysta z efektów poprzedniej. Zacznij od lekcji 01.

## Diagramy

Diagramy znajdują się w katalogu [Diagrams](Diagrams/). Są specyfikacją dydaktyczną i pokazują przepływ danych w każdej lekcji.

| Plik | Zastosowanie |
|---|---|
| [00-manual-registration.svg](Diagrams/00-manual-registration.svg) | punkt wyjścia: ręczna rejestracja agentów |
| [01-type-information.svg](Diagrams/01-type-information.svg) | lekcja 01 – metadane typu |
| [02-agent-discovery.svg](Diagrams/02-agent-discovery.svg) | lekcja 02 – wykrywanie agentów |
| [03-activation.svg](Diagrams/03-activation.svg) | lekcja 03 – tworzenie instancji |
| [04-attributes.svg](Diagrams/04-attributes.svg) | lekcja 04 – metadane przez atrybut |
| [05-agent-selection.svg](Diagrams/05-agent-selection.svg) | lekcja 05 – wybór agentów |
| [06-tool-discovery.svg](Diagrams/06-tool-discovery.svg) | lekcja 06 – wykrywanie narzędzi |
| [07-parameters.svg](Diagrams/07-parameters.svg) | lekcja 07 – analiza sygnatur |
| [08-function-calling.svg](Diagrams/08-function-calling.svg), [08b-rejected-tool.svg](Diagrams/08b-rejected-tool.svg) | lekcja 08 – Function Calling i odrzucone narzędzie |
| [09-async-tools.svg](Diagrams/09-async-tools.svg) | lekcja 09 – asynchroniczne narzędzia |
| [10-performance.svg](Diagrams/10-performance.svg), [10b-direct-call.svg](Diagrams/10b-direct-call.svg), [10c-reflection-call.svg](Diagrams/10c-reflection-call.svg) | lekcja 10 – koszt wywołania bezpośredniego i refleksyjnego |
| [11-plugins.svg](Diagrams/11-plugins.svg) | lekcja 11 – dynamiczne ładowanie agentów (opcjonalne) |

## Wymagania

- .NET 10 SDK (projekt jest na `net10.0`).
- Dowolny edytor C# (Visual Studio, Rider lub VS Code z rozszerzeniem C#).

Sprawdź wersję SDK:

```bash
dotnet --version
```

## Uruchomienie

Z katalogu głównego repozytorium:

```bash
dotnet run --project src/AgentHub
```

Aplikacja wypisuje w konsoli diagnostykę kolejnych lekcji oraz przebieg pipeline'u analiz. Po zakończeniu obliczeń wypisuje czas wykonania.

## Struktura

- `src/AgentHub/` – kod aplikacji rozwijany w module (`Agents/`, `Handlers/`, `Program.cs`).
- `docs/06-ReflectionAndAttributes/` – ten opis, lekcje, wprowadzenie (00) i diagramy.
- `tasks/TASK-ReflectionAndAttributes.md` – opis zadania modułu (w repozytorium szkoleniowym: `tasks/`).

## Pojęcia w grafie wiedzy

- [[Pojecia/Refleksja i atrybuty|Refleksja i atrybuty]]
