using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Rendering;

namespace Gravinium.UnifiedRayTracing.Editor.Tests
{
    using UnityEngine;
    using UnityEngine.Rendering;

    internal sealed partial class RayTracingTests
    {
        private const string PackagePath = "Packages/org.gravinium.urt/";
        private const string ShaderPath =
          PackagePath + "Tests/Editor/UnifiedRayTracing/TriangleHitMiss.gurtshader";
        
        [Test]
        public void ImportsComputeShaderWithBothKernels()
        {
            var shader = AssetDatabase.LoadAssetAtPath<ComputeShader>(ShaderPath);
            Assert.That(shader, Is.Not.Null, $"Compute shader missing at {ShaderPath}");

            var errors = ShaderUtil.GetComputeShaderMessages(shader)
                .Where(message => message.severity == ShaderCompilerMessageSeverity.Error)
                .Select(message => message.message)
                .ToArray();

            Assert.That(errors, Is.Empty, string.Join("\n", errors));
            Assert.That(shader.HasKernel("MainRayGenShader"), Is.True);
            Assert.That(shader.HasKernel("ComputeIndirectDispatchDims"), Is.True);
        }

        [Test]
        public void LoadsComputeResourcesFromGraviniumPackage()
        {
            LoadComputeResources();
        }

        [TestCase(RayTracingBackend.Compute)]
        [TestCase(RayTracingBackend.Hardware)]
        public void TracesTriangleHitAndMiss(RayTracingBackend backend)
        {
            if (!RayTracingContext.IsBackendSupported(backend))
                Assert.Ignore($"{backend} is unavailable on {SystemInfo.graphicsDeviceType}.");

            var shaderType = backend == RayTracingBackend.Compute
                ? typeof(ComputeShader)
                : typeof(RayTracingShader);

            var shaderAsset = AssetDatabase.LoadAssetAtPath(ShaderPath, shaderType);
            Assert.That(shaderAsset, Is.Not.Null, $"Missing {shaderType.Name} in {ShaderPath}");

            var resources = backend == RayTracingBackend.Compute
                ? LoadComputeResources()
                : new RayTracingResources();

            var triangle = new Mesh();
            try
            {
                triangle.vertices = new[]
                {
                    new Vector3(-1, -1, 0),
                    new Vector3(1, -1, 0),
                    new Vector3(0, 1, 0),
                };
                triangle.triangles = new[] { 0, 1, 2 };

                using var context = new RayTracingContext(backend, resources);
                var shader = context.CreateRayTracingShader(shaderAsset);
                using var bvh = context.CreateAccelerationStructure(new AccelerationStructureOptions());

                bvh.AddInstance(new MeshInstanceDesc(triangle)
                {
                    localToWorldMatrix = Matrix4x4.Translate(new Vector3(0, 0, 5)),
                    enableTriangleCulling = false,
                });

                const uint rayCount = 2;
                using var scratch = RayTracingHelper.CreateScratchBufferForBuildAndDispatch(
                    bvh, shader, rayCount, 1, 1);
                using var output = new GraphicsBuffer(
                    GraphicsBuffer.Target.Structured, (int)rayCount, sizeof(float));

                var results = new[] { -999f, -999f };
                output.SetData(results);

                using var cmd = new CommandBuffer { name = "Gravinium URT smoke test" };
                bvh.Build(cmd, scratch);
                shader.SetAccelerationStructure(cmd, "_TestScene", bvh);
                shader.SetBufferParam(cmd, Shader.PropertyToID("_TestResults"), output);
                shader.Dispatch(cmd, scratch, rayCount, 1, 1);
                Graphics.ExecuteCommandBuffer(cmd);
                output.GetData(results);

                Assert.That(results[0], Is.EqualTo(5f).Within(0.001f),
                    "Ray 0 should hit at z = 5.");
                Assert.That(results[1], Is.EqualTo(-1f), "Ray 1 should miss.");
            }
            finally
            {
                Object.DestroyImmediate(triangle);
            }
        }

        private static RayTracingResources LoadComputeResources()
        {
            var r = new RayTracingResources();
            r.Load();

            var shaders = new[]
            {
                (nameof(r.geometryPoolKernels), r.geometryPoolKernels),
                (nameof(r.copyBuffer), r.copyBuffer),
                (nameof(r.copyPositions), r.copyPositions),
                (nameof(r.bitHistogram), r.bitHistogram),
                (nameof(r.scatter), r.scatter),
                (nameof(r.blockReducePart), r.blockReducePart),
                (nameof(r.blockScan), r.blockScan),
                (nameof(r.buildHlbvh), r.buildHlbvh),
                (nameof(r.restructureBvh), r.restructureBvh),
            };

            foreach (var (name, shader) in shaders)
            {
                Assert.That(shader, Is.Not.Null, $"RayTracingResources.Load() could not load {name}.");
                Assert.That(AssetDatabase.GetAssetPath(shader), Does.StartWith(PackagePath), name);
            }

            return r;
        }
    }
}