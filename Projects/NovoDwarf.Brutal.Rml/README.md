# NovoDwarf.Brutal.Rml

GLFW input and Vulkan rendering adapters for NovoDwarf.Rml using BRUTAL. Targets .NET 10 and .NET 11.

Create `RmlGlfwInput` with a GLFW window and `RmlContext`. Create `RmlVulkanRenderer` with an `RmlVulkanDevice`, render data, SPIR-V shaders and the frame count. The application owns the Vulkan objects and their synchronization; dispose the input and renderer before their dependencies. The Rml native runtime currently supports Windows x64.
