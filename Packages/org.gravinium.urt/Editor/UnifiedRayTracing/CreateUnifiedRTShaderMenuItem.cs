using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.ProjectWindowCallback;

namespace Gravinium.UnifiedRayTracing.Editor
{
    using UnityEditor;

    internal class ShaderTemplates
    {
        internal static readonly Texture2D shaderIcon = EditorGUIUtility.IconContent("d_TextAsset Icon").image as Texture2D;

        [MenuItem("Assets/Create/Shader/Gravinium Unified Ray Tracing Shader", false, 1)]
        internal static void CreateNewUnifiedRayTracingShader()
        {
            ProjectWindowUtil.CreateAssetWithContent(
                "NewGraviniumUnifiedRayTracingShader.gurtshader",
                shaderContent,
                shaderIcon);
        }

const string shaderContent =
@"#include ""Packages/org.gravinium.urt/Runtime/UnifiedRayTracing/TraceRayAndQueryHit.hlsl""

UNIFIED_RT_DECLARE_ACCEL_STRUCT(_AccelStruct);

void RayGenExecute(UnifiedRT::DispatchInfo dispatchInfo)
{
    // Example code:
    UnifiedRT::Ray ray;
    ray.origin = 0;
    ray.direction = float3(0, 0, 1);
    ray.tMin = 0;
    ray.tMax = 1000.0f;
    UnifiedRT::RayTracingAccelStruct accelStruct = UNIFIED_RT_GET_ACCEL_STRUCT(_AccelStruct);
    UnifiedRT::Hit hitResult = UnifiedRT::TraceRayClosestHit(dispatchInfo, accelStruct, 0xFFFFFFFF, ray, 0);
    if (hitResult.IsValid())
    {
        // Handle found intersection
    }

}
";
    }
}


