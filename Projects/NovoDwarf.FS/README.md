# NovoDwarf.FS

Interfaces and local implementations for common file system operations, including files, directories, paths and symbolic links. Targets .NET 10 and .NET 11.

The example uses the `Microsoft.Extensions.DependencyInjection` package for the service provider.

```csharp
using Microsoft.Extensions.DependencyInjection;
using NovoDwarf.FS.Extensions;
using NovoDwarf.FS.Files.Interfaces;

var services = new ServiceCollection();
services.AddFileSystemServices();
using var provider = services.BuildServiceProvider();
var reader = provider.GetRequiredService<IFileReader>();
```

The default implementations use the local operating system. File permissions, symbolic link support and exceptions depend on the platform. Streams returned by the library belong to the caller and must be disposed.
