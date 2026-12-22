# Lekcja 01 – Informacje o typach

> **Cel:** poznać klasę `Type` i użyć `typeof`, `GetType`, `GetProperties`, `GetMethods` oraz `GetInterfaces` do opisania istniejącego agenta.

## 1. Wymaganie biznesowe

Administrator chce poznać możliwości istniejących agentów, bez czytania ich kodu. Program ma wypisać nazwę typu, typ bazowy, właściwości, metody i interfejsy wybranego agenta.

## 2. Stan początkowy

W `src/AgentHub` istnieje już interfejs `IAgent` z metodą `Task<string> GenerateAsync(string prompt, CancellationToken token)`. Agenci `FinalcialAgent`, `RiskAgent` i `TechnicalAgent` go implementują. Z tego powodu wynik tej lekcji różni się od wersji startowej z materiałów: `GetInterfaces()` zwróci jeden interfejs, a nie zero.

Uwaga dotycząca nazwy: klasa nazywa się `FinalcialAgent` (z literówką) i znajduje się w przestrzeni nazw `AgentHub.Agents`. W tym materiale używamy nazwy zgodnej z kodem.

## 3. Diagram

![Informacje o typach](Diagrams/01-type-information.svg)

`FinalcialAgent` → `GetType()` → metadane typu (nazwa, typ bazowy, członkowie, interfejsy).

## 4. Zmiany w kodzie

Wszystkie zmiany wykonujemy w pliku `src/AgentHub/Program.cs`.

**Krok 1.** Na początku pliku dodaj using:

```csharp
using System.Reflection;
```

**Krok 2.** Po linii `var client = new AiClient(httpClient);` dodaj porównanie `typeof` z `GetType()` oraz wywołanie metody diagnostycznej:

```csharp
// ===== Lekcja 01 – informacje o typach =====
IAgent financialAgent = new FinalcialAgent(client);
$"typeof == GetType: {typeof(FinalcialAgent) == financialAgent.GetType()}".WriteLine(MessageType.Diagnostic);
PrintTypeInformation(financialAgent.GetType());
```

**Krok 3.** Na końcu pliku, w sekcji funkcji lokalnych, dodaj metodę `PrintTypeInformation`:

```csharp
static void PrintTypeInformation(Type type)
{
    $"Type: {type.FullName}".WriteLine(MessageType.Diagnostic);
    $"Base type: {type.BaseType?.FullName}".WriteLine(MessageType.Diagnostic);

    var allMethods = type.GetMethods();
    var declaredMethods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
    var properties = type.GetProperties();
    var interfaces = type.GetInterfaces();

    foreach (var method in declaredMethods)
    {
        $"Method: {method.ReturnType.Name} {method.Name}({string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"))})".WriteLine(MessageType.Diagnostic);
    }

    $"Properties: {properties.Length}, declared methods: {declaredMethods.Length}, all methods: {allMethods.Length}, interfaces: {interfaces.Length}".WriteLine(MessageType.Diagnostic);
}
```

Nie dodawaj żadnych nowych klas ani pakietów. Pozostały przepływ aplikacji (analizy, raport, wysyłka) pozostaje bez zmian.

## 5. Zastanów się

**Pytanie:** Dlaczego `GetMethods()` bez flagi `DeclaredOnly` zwraca kilka metod, a nie jedną?

Podpowiedź: sprawdź, skąd pochodzą metody `ToString`, `Equals`, `GetHashCode` i `GetType`. Porównaj liczbę `all methods` z `declared methods` w wyniku.

**Odpowiedź:** Bez `DeclaredOnly` `GetMethods()` zwraca także publiczne metody odziedziczone po `System.Object`: `ToString`, `Equals`, `GetHashCode` i `GetType`. Razem z `GenerateAsync` daje to pięć metod (`all methods: 5`), z czego tylko jedna jest zadeklarowana w `FinalcialAgent` (`declared methods: 1`).

**Pytanie:** Dlaczego `GetProperties()` zwraca zero elementów? Czy to błąd?

**Odpowiedź:** To nie błąd. `FinalcialAgent` nie deklaruje żadnych publicznych właściwości, a `client` z primary constructora jest tylko parametrem, nie właściwością, więc zero wyników jest poprawne.

## 6. Pułapki

- `typeof(T)` działa na etapie kompilacji i wymaga nazwy typu. `GetType()` działa na istniejącym obiekcie i zwraca typ środowiska uruchomieniowego. Dla `object o = financialAgent;` nadal dostaniesz `FinalcialAgent`, a nie `object` ani `IAgent`.
- `GetType()` nie zwraca typu zmiennej, tylko typ faktycznego obiektu. Dla zmiennej `IAgent` wynik będzie konkretnym agentem.
- Metody zwracające `Task<string>` mają nazwę zwrotną `Task`1`. Backtick i liczba oznaczają typ generyczny; typ argumentu `string` pojawi się dopiero w pełnej nazwie typu.
- Build projektu może pokazać dwa ostrzeżenia (`CS8604`, `CS8622`) z istniejącego kodu. Nie są związane z refleksją i nie blokują kompilacji.

## 7. Oczekiwany rezultat

Po uruchomieniu aplikacji w konsoli, przed uruchomieniem pipeline'u analiz, pojawią się linie podobne do poniższych (przykład dla aktualnego stanu repozytorium):

```
typeof == GetType: True
Type: AgentHub.Agents.FinalcialAgent
Base type: System.Object
Method: Task`1 GenerateAsync(String prompt, CancellationToken token)
Properties: 0, declared methods: 1, all methods: 5, interfaces: 1
```

## 8. Podsumowanie

- `Type` opisuje typ w czasie działania programu i daje dostęp do jego członków.
- `typeof(T)` znasz z kodu, `GetType()` odpowiada na pytanie o typ obiektu, który już istnieje.
- Metody `GetProperties`, `GetMethods` i `GetInterfaces` zwracają to, co typ deklaruje lub dziedziczy. Flagi `BindingFlags` decydują, co dokładnie zostanie zwrócone.

## 9. Przejście dalej

Lekcja 02 – [Automatyczne wykrywanie agentów](02-AgentDiscovery.md). Tam użyjemy `Assembly.GetTypes()` i sprawdzimy, które typy są agentami, bez ręcznej listy w `Program.cs`. Metoda `PrintTypeInformation` zostanie wykorzystana jako narzędzie diagnostyczne.
