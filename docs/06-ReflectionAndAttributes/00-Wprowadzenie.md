# 00. Wprowadzenie: refleksja w C# i .NET

Refleksja (`System.Reflection`) pozwala programowi odczytywać metadane typów, składowych i zestawów (assembly) oraz dynamicznie tworzyć obiekty i wywoływać metody w czasie działania aplikacji, bez znajomości tych typów podczas kompilacji.

Typowe zastosowania:

- wykrywanie klas implementujących dany interfejs (np. wtyczki, handlery, polecenia),
- odczytywanie konfiguracji i opisów zapisanych w atrybutach,
- tworzenie obiektów na podstawie nazwy typu z pliku konfiguracyjnego,
- generyczne narzędzia: serializacja, mapowanie obiektów, walidacja, testy.

## Mechanizmy refleksji i ich zastosowanie

| Mechanizm refleksji | Zastosowanie praktyczne |
|---|---|
| `typeof`, `GetType()` | Inspekcja typu obiektu |
| `GetProperties()` | Odczytywanie właściwości obiektu |
| `GetMethods()` | Wykrywanie dostępnych operacji |
| `GetParameters()` | Odczytywanie parametrów operacji |
| `GetCustomAttribute()` | Odczytywanie metadanych |
| `Assembly.GetTypes()` | Automatyczne wykrywanie typów w zestawie |
| `Activator.CreateInstance()` | Dynamiczne tworzenie instancji |
| `MethodInfo.Invoke()` | Dynamiczne wykonywanie operacji |
| `Assembly.LoadFrom()` | Ładowanie zestawu z pliku w czasie działania aplikacji |

## Podstawowe pojęcia

- **`Type`** – opis typu: nazwa, klasa bazowa, interfejsy, konstruktory, składowe.
- **`MemberInfo`** – wspólna klasa bazowa dla `PropertyInfo`, `MethodInfo`, `FieldInfo` i `ConstructorInfo`.
- **`ParameterInfo`** – opis parametru metody (nazwa, typ, wartość domyślna).
- **`Assembly`** – zestaw (plik `.dll` / `.exe`) zawierający typy.
- **`Attribute`** – metadane dołączane do typów i składowych, odczytywane przez refleksję.

## Inspekcja typu

```csharp
object obj = new Invoice();

Type runtimeType = obj.GetType();   // typ faktyczny obiektu
Type compileType = typeof(Invoice); // typ znany w czasie kompilacji

Console.WriteLine(runtimeType.Name);
Console.WriteLine(runtimeType.BaseType?.Name);
Console.WriteLine(string.Join(", ", runtimeType.GetInterfaces().Select(i => i.Name)));
```

`GetType()` zwraca typ faktyczny obiektu, nawet gdy zmienna jest typu bazowego lub interfejsu. `typeof(T)` działa na typie podanym w kodzie.

## Odczytywanie właściwości i parametrów

```csharp
var type = typeof(Invoice);

foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
    Console.WriteLine($"{property.PropertyType.Name} {property.Name}");

var method = type.GetMethod(nameof(Invoice.Calculate));
foreach (var parameter in method!.GetParameters())
    Console.WriteLine($"{parameter.ParameterType.Name} {parameter.Name}");
```

## Odczytywanie metadanych z atrybutów

Własny atrybut opisuje metody, które mają być wykrywane automatycznie:

```csharp
[AttributeUsage(AttributeTargets.Method)]
public sealed class CommandAttribute(string name, string description) : Attribute
{
    public string Name { get; } = name;
    public string Description { get; } = description;
}

public class ReportCommands
{
    [Command("daily", "Generuje raport dzienny")]
    public string Daily() => "...";

    [Command("monthly", "Generuje raport miesięczny")]
    public string Monthly() => "...";

    public string Helper() => "..."; // brak atrybutu – zostanie pominięta
}
```

Wykrywanie:

```csharp
foreach (var method in typeof(ReportCommands).GetMethods(BindingFlags.Public | BindingFlags.Instance))
{
    var attribute = method.GetCustomAttribute<CommandAttribute>();
    if (attribute is null)
        continue;

    Console.WriteLine($"{attribute.Name}: {attribute.Description} -> {method.Name}");
}
```

`GetCustomAttribute<T>()` zwraca `null`, gdy składowa nie ma danego atrybutu, dzięki czemu można filtrować składowe.

## Automatyczne wykrywanie typów

Typowy przypadek to znalezienie wszystkich klas implementujących interfejs i posiadających konstruktor o określonej sygnaturze:

```csharp
public static List<Type> FindImplementations<T>(Assembly assembly) =>
    assembly.GetTypes()
        .Where(type =>
            typeof(T).IsAssignableFrom(type)
            && type.IsClass
            && !type.IsAbstract
            && !type.ContainsGenericParameters
            && type.GetConstructor([typeof(ILogger)]) is not null)
        .ToList();
```

Każdy warunek ma znaczenie: bez `IsAbstract` i `IsClass` wykryto by interfejsy i klasy bazowe, bez `ContainsGenericParameters` – otwarte typy generyczne, a bez sprawdzenia konstruktora nie dałoby się utworzyć instancji.

## Dynamiczne tworzenie instancji

```csharp
var handlers = FindImplementations<IHandler>(typeof(Program).Assembly)
    .Select(type => (IHandler)Activator.CreateInstance(type, logger)!)
    .ToArray();
```

`Activator.CreateInstance(type, args)` wywołuje konstruktor pasujący do przekazanych argumentów. Gdy konstruktor nie istnieje, zgłaszany jest wyjątek – dlatego wykrywanie filtruje typy wcześniej.

## Dynamiczne wywoływanie metod

```csharp
MethodInfo method = typeof(ReportCommands).GetMethod(nameof(ReportCommands.Daily))!;
var target = new ReportCommands();

object? result = method.Invoke(target, null);
```

Pierwszy argument `MethodInfo.Invoke` to **obiekt, na którym metoda jest wywoływana**, a drugi to tablica argumentów (`null` dla metody bez parametrów). Dla metod statycznych pierwszy argument to `null`.

Metoda zwracająca `Task` wymaga awaitowania wyniku:

```csharp
var task = (Task<string>)method.Invoke(target, [input, cancellationToken])!;
string text = await task;
```

## Ładowanie zestawów

```csharp
Assembly plugin = Assembly.LoadFrom(@"plugins\MyPlugin.dll");
var types = FindImplementations<IHandler>(plugin);
```

`Assembly.LoadFrom` pozwala dołączać nowy kod bez przebudowy aplikacji (wtyczki). Zestaw ładowany z pliku powinien pochodzić z zaufanego źródła, ponieważ jego kod zostanie wykonany.

## Wyjątki w refleksji

Wyjątki zgłoszone w metodzie wywołanej przez `MethodInfo.Invoke` są opakowane w `TargetInvocationException`. Prawdziwy wyjątek znajduje się w `InnerException`:

```csharp
try
{
    method.Invoke(target, null);
}
catch (TargetInvocationException ex) when (ex.InnerException is not null)
{
    throw ex.InnerException;
}
```

Analogicznie `Activator.CreateInstance` może zgłosić `MissingMethodException`, a `Assembly.LoadFrom` – `FileNotFoundException` lub `BadImageFormatException`.

## Zalety i koszty

| Zalety | Koszty i ryzyka |
|---|---|
| Rozszerzalność bez zmian w kodzie głównym | Wolniejsze niż wywołanie bezpośrednie (cache `MethodInfo` ogranicza koszt) |
| Metadane w atrybutach opisują zachowanie | Brak sprawdzenia typów w czasie kompilacji – błędy wychodzą w runtime |
| Wykrywanie wtyczek i konfiguracji | Trudniejsza analiza i debugowanie |
| Dynamiczne wywołania bez znajomości typu | Problemy z trimmingiem i Native AOT (wymagają adnotacji `DynamicallyAccessedMembers`) |

## Dobre praktyki

1. **Cache'uj wyniki refleksji.** `GetMethods()` i `GetCustomAttribute()` są kosztowne – wykonuj je raz, np. przy starcie aplikacji.
2. **Filtruj jak najwcześniej.** Używaj `BindingFlags` i warunków w `Where`, aby nie analizować zbędnych składowych.
3. **Używaj refleksji tam, gdzie to uzasadnione.** Gdy typ jest znany w czasie kompilacji, zwykłe wywołanie jest prostsze, szybsze i bezpieczniejsze.
4. **Waliduj dane z zewnątrz.** Przed wywołaniem sprawdź, czy metoda ma oczekiwaną sygnaturę (`GetParameters()`, typ zwracany).
5. **Nie ładuj niezaufanych zestawów.** `Assembly.LoadFrom` uruchamia kod z pliku.
6. **Obsługuj `TargetInvocationException`.** Rozpakowuj `InnerException`, aby zachować prawdziwą przyczynę błędu.

## Powiązane materiały

- Dokumentacja Microsoft: [Reflection in .NET](https://learn.microsoft.com/dotnet/fundamentals/reflection/reflection)
