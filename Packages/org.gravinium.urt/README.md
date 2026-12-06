# Gravinium Unified Ray Tracing

GURT is a Unity 6.0 port of Unity's Unified Ray Tracing library for Editor tools
and baking. The v1.0 target is Unity `6000.0.67f1` with the Built-in Render
Pipeline.

- **C# Namespace and Assembly** `Gravinium.UnifiedRayTracing`
- **Shader Files** `.gurtshader`
- **Create a shader** Assets -> Create -> Shader -> Gravinium Unified Ray
Tracing Shader

 Use `RayTracingContext.IsBackendSupported` to check availability before
selecting a backend.

See the [project README](https://github.com/Gravinium-VR/UnifiedRayTracing#readme)
for installation, backend requirements, and migration from Unity URT.
The [triangle hit and miss test](Tests/Editor/UnifiedRayTracing/RayTracingTests.cs)
shows how to build an acceleration structure, dispatch rays, and read back the
results.

## License

See [LICENSE.md](LICENSE.md) for the Unity Companion License and
[THIRD PARTY NOTICES.md](THIRD%20PARTY%20NOTICES.md) for component licenses.