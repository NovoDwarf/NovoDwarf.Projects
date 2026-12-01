# NovoDwarf.Rml

Managed RmlUi bridge for .NET 10 and .NET 11. `RmlContext` loads a font and RML document and exposes input, rendering data and UI actions. Dispose the context when finished.

```csharp
using NovoDwarf.Rml;

using var ui = new RmlContext("font.ttf", "document.rml");
ui.BeginFrame();
ui.Update(1280, 720, 1);
ui.Render();
```

The bundled native runtime supports Windows x64. Only one context can be active per process. Rendering requires a separate backend, such as NovoDwarf.Brutal.Rml.
