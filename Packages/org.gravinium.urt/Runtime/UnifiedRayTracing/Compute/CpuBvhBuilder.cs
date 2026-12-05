#if UNITY_EDITOR
using System;
using UnityEditor.Embree;

namespace Gravinium.UnifiedRayTracing
{
    internal static class CpuBvhBuilder
    {
        internal static uint[] Build(GpuBvhBuildOptions options, Span<GpuBvhPrimitiveDescriptor> primitives)
        {
            if (primitives.IsEmpty)
                throw new ArgumentException("At least one primitive is required.", nameof(primitives));

            if (options.maxLeafSize == 0)
                throw new ArgumentException("maxLeafSize must be greater than zero.", nameof(options));

            return GpuBvh.Build(options, primitives);
        }
    }
}
#endif