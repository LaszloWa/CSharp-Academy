# `using` directive vs `using` statement

C# uses the keyword `using` for two unrelated things.

## `using` directive: about names (compile time)

Tells the compiler how to resolve names in this file. It produces no code and does nothing at runtime.

```csharp
using Microsoft.Data.Sqlite;                          // import: write SqliteConnection instead of the full name
using static System.Console;                          // static import: write WriteLine() instead of Console.WriteLine()
using SqlParameters = KeyValuePair<string, object>[]; // alias: a nickname for a type
```

- Goes at the top of a file or inside a `namespace`, never inside a class or method.
- Applies only to the file it is in, unless it is written as `global using`.
- An alias is **not a new type**. `SqlParameters` and `KeyValuePair<string, object>[]` are the same type, so they can be used interchangeably.
- An alias ignores the other `using` directives in the same scope. At the top of the file you need the full name (`System.Collections.Generic.KeyValuePair<...>`); inside the namespace the short name works.

## `using` statement: about cleanup (runtime)

Makes sure an object that holds a resource (a database connection, a file) is cleaned up when you're done with it, by calling `Dispose()`.

```csharp
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();
    // ...
} // connection.Dispose() is called here, even if something above threw an exception
```

Shorter form (C# 8+). The object is disposed at the end of the enclosing block:

```csharp
using var connection = new SqliteConnection(connectionString);
```

- Goes inside a method, like any other statement.
- Only works with types that implement `IDisposable`.
- It's the same as `try { ... } finally { connection.Dispose(); }`. There is **no `catch`**, so exceptions still go to the caller; `using` only guarantees the cleanup.

## Summary

|              | `using` directive          | `using` statement              |
|--------------|----------------------------|--------------------------------|
| Purpose      | Names: import or alias     | Cleanup: dispose a resource    |
| When         | Compile time               | Runtime                        |
| Where        | Top of file / in namespace | Inside a method                |
| Example      | `using System.Globalization;` | `using (var conn = ...) { }` |
