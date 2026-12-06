# Changelog

## [1.0.0]

### Added

- Initial release of Gravinium Unified Ray Tracing for Unity `6000.0.67f1`.
- `.gurtshader` importer and shader creation menu for the compute and hardware
ray-tracing variants.
- EditMode tests for shader import, resource loading, triangle hits and misses,
ray distance limits, instance masks, acceleration structure rebuilds, and 
partial workgroups.

### Changed from Unity URT

- Moved the C# API and Assemblies into the Gravinium namespace and remapped
package asset GUIDs.
- Adapted shader importing and hardware shader API calls to Unity 6.0.
- Updated shader includes and resource loading to use the GURT package.
- Guarded the CPU BVH builder against empty inputs before calling Unity's native
builder (was crashing Unity).