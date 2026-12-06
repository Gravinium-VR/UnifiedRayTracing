# Gravinium Unified Ray Tracing

Gravinium Unified Ray Tracing (GURT) is a port of Unity's Unified Ray Tracing
library to Unity 6.0. It gives Unity tools a C# and HLSL API for building
acceleration structures and tracing rays against meshes.

The v1.0 target is Editor tools and baking in Unity `6000.0.67f1` with the
Built-in Render Pipeline. The package can be used in ordinary Unity projects
and in VRChat projects using a compatible Unity 6 SDK. For VRChat, use GURT
in the Editor to generate assets or baked data. There is no supported runtime
for the VRChat platform.

## Install

### VRChat Creator Companion

With VCC open, visit the Gravinium VPM Registry at [vpm.gravinium.org](https://vpm.gravinium.org).

On the website, you can click any of the "Add to VCC" buttons and VCC should
open allowing the listing to be added.

Once the package is added to VCC, you can navigate to your project and add it
with the plus button.

or: 

In the Creator Companion, open **Settings -> Packages -> Add Repository** and
enter:

```text
https://gravinium-vr.github.io/UnifiedRayTracing/index.json
```

Open **Manage Project** for your Unity 6 project and add
**Gravinium Unified Ray Tracing**.

### Unity Package Manager

In Unity's **Package Manager**, click **+ -> Install package from git URL**
and paste:

```text
https://github.com/Gravinium-VR/UnifiedRayTracing.git?path=/Packages/org.gravinium.urt#1.0.0
```

## Quick start

1. Create a shader with **Assets -> Create -> Shader -> Gravinium Unified Ray
Tracing Shader**.
2. In your Editor code, import `Gravinium.UnifiedRayTracing`. If your code
uses an assembly definition, add a reference to the assembly with the same name.
3. For a compute bake, create `RayTracingResources`, call `Load()`, and
create a `RayTracingContext` with `RayTracingBackend.Compute`.
4. Load your `.gurtshader` through the context. Add mesh instances to an
acceleration structure, build it, bind it to the shader, and dispatch rays.

For a working example from mesh creation through GPU readback, see
[`TracesTriangleHitAndMiss`](Packages/org.gravinium.urt/Tests/Editor/UnifiedRayTracing/RayTracingTests.cs)
and its companion [`TriangleHitMiss.gurtshader`](Packages/org.gravinium.urt/Tests/Editor/UnifiedRayTracing/TriangleHitMiss.gurtshader).

## Graphics Backends

| Backend | Editor Requirements |
| ------- | ------------------- |
| Compute | A GPU and graphics API with compute shader support. Tested on Windows with Direct3D 11 |
| Hardware | On Windows, Direct3D 12 and a GPU and driver with hardware ray-tracing support. |

Use `RayTracingContext.IsBackendSupported(backend)` to check the current Editor
session. The importer generates compute and hardware shader variants. If Unity
reports that the hardware variant is unsupported on Direct3D 11, select the
compute backend for the bake.

## Porting code from Unity URT

| What to update | Unity URT | GURT |
| -------------- | --------- | ---- |
| C# Namespace | `UnityEngine.Rendering.UnifiedRayTracing` | `Gravinium.UnifiedRayTracing` |
| Runtime Assembly Reference | `Unity.UnifiedRayTracing.Runtime` | `Gravinium.UnifiedRayTracing` |
| Shader File Extension | `.urtshader` | `.gurtshader` |

In shader sources, update URT include paths to point into `Packages/org.gravinium.urt/Runtime/UnifiedRayTracing/`. HLSL still uses the
`UnifiedRT::` namespace.

## License and credits

GURT is maintained by Gravinium and derived from
[Unity Graphics](https://github.com/Unity-Technologies/Graphics) at commit
`47a1030e170cd7a860256e9cca094c8f99e0279f`.

See the [Unity Companion License](LICENSE),
[third-party notices](Packages/org.gravinium.urt/THIRD%20PARTY%20NOTICES.md),
and [changelog](CHANGELOG.md).