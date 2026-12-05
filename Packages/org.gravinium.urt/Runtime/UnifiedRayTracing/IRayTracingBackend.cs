using System;

namespace Gravinium.UnifiedRayTracing
{
    using UnityEngine;
    using UnityEngine.Rendering;

    internal interface IRayTracingBackend
    {
        IRayTracingShader CreateRayTracingShader(
            Object shader,
            string kernelName,
            GraphicsBuffer dispatchBuffer);

        IRayTracingAccelStruct CreateAccelerationStructure(
            AccelerationStructureOptions options,
            ReferenceCounter counter);

        ulong GetRequiredTraceScratchBufferSizeInBytes(uint width, uint height, uint depth);
    }
}
