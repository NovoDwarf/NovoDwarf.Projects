# NovoDwarf.Godot.Slang

Compute helper for Godot's local RenderingDevice and imported shader resources. Targets .NET 10 and .NET 11 and references a GodotSharp development build.

```csharp
using NovoDwarf.Godot.Slang;

using var task = new SlangComputeTask("res://compute.glsl");
float[] output = task.Dispatch(width, height, parameters, inputs);
```

The shader must match the buffer layout expected by the library. `kernelIndex` is currently ignored. Calls execute on the caller's thread; the helper does not schedule work on the render thread. GPU and Godot runtime support must be validated in the consuming application.
