# NovoDwarf.Utilities

Small helpers for disposable resources, collections and argument validation. Targets .NET 10 and .NET 11.

```csharp
using NovoDwarf.Utilities.Resources;

using var resources = new DisposableList();
resources.Add(File.OpenRead("data.txt"));
```

`DisposableList` disposes its items in insertion order and collects disposal failures in an `AggregateException`. `DisposableSmart` disposes its wrapped resource at most once.
