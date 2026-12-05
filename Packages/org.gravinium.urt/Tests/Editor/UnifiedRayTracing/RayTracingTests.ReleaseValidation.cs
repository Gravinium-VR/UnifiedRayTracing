using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gravinium.UnifiedRayTracing.Editor.Tests
{
    internal sealed partial class RayTracingTests
    {
        private const string ValidationShaderPath = 
            PackagePath + "Tests/Editor/UnifiedRayTracing/ReleaseValidation.gurtshader";

        [Test]
        public void AnyHit_RespectsMaxDistance()
        {
            WithValidationScene((bvh, shader, triangle) =>
            {
                AddTriangle(bvh, triangle, z: 5f, instanceId: 11);

                var results = TraceValidationRays(
                    bvh,
                    shader,
                    ValidationRay(maxDistance: 4f, anyHit: true),
                    ValidationRay(maxDistance: 6f, anyHit: true));

                Assert.That(results[0].x, Is.EqualTo(0f), "The short ray should be clear.");
                Assert.That(results[1].x, Is.EqualTo(1f), "The longer ray should be blocked.");
            });
        }

        [Test]
        public void ClosestHit_PicksNearestMatchingInstance()
        {
            WithValidationScene((bvh, shader, triangle) =>
            {
                AddTriangle(bvh, triangle, z: 9f, instanceId: 22, mask: 0x02);
                AddTriangle(bvh, triangle, z: 5f, instanceId: 11, mask: 0x01);

                var results = TraceValidationRays(
                    bvh,
                    shader,
                    ValidationRay(mask: 0x03),
                    ValidationRay(mask: 0x02),
                    ValidationRay(mask: 0x04));

                AssertValidationHit(results[0], 5f, 11, "Both instances visible.");
                AssertValidationHit(results[1], 9f, 22, "Only the farther instance is visible.");
                AssertValidationHit(results[2], -1f, -1, "Neither instance is visible.");
            });
        }

        [Test]
        public void ClearAndRebuild_DiscardsOldGeometry()
        {
            WithValidationScene((bvh, shader, triangle) =>
            {
                AddTriangle(bvh, triangle, z: 5f, instanceId: 11);
                AssertValidationHit(TraceValidationRays(
                        bvh,
                        shader,
                        ValidationRay())[0],
                    5f,
                    11,
                    "Initial build.");

                bvh.ClearInstances();
                AssertValidationHit(TraceValidationRays(
                        bvh,
                        shader,
                        ValidationRay())[0],
                    -1f,
                    -1,
                    "Build after clearing all instances.");

                AddTriangle(bvh, triangle, z: 7f, instanceId: 22);
                AssertValidationHit(TraceValidationRays(
                        bvh,
                        shader,
                        ValidationRay())[0],
                    7f,
                    22,
                    "Build after adding the triangle at a new distance.");
            });
        }

        [Test]
        public void Dispatch_WritesEveryRayAcrossPartialWorkgroup()
        {
            WithValidationScene((bvh, shader, triangle) =>
            {
                AddTriangle(bvh, triangle, z: 5f, instanceId: 11);

                var rays = new Vector4[(int)shader.GetThreadGroupSizes().x + 1];
                for (int i = 0; i < rays.Length; i++) rays[i] = ValidationRay(x: i % 2 == 0 ? 0f : 3f);

                var results = TraceValidationRays(bvh, shader, rays);
                for (int i = 0; i < results.Length; i++)
                {
                    bool shouldHit = i % 2 == 0;
                    AssertValidationHit(
                        results[i],
                        shouldHit ? 5f : -1f, shouldHit ? 11 : -1, $"Ray {i} of {rays.Length}.");
                }
            });
        }

        private static void WithValidationScene(System.Action<IRayTracingAccelStruct, IRayTracingShader, Mesh> test)
        {
            if (!RayTracingContext.IsBackendSupported(RayTracingBackend.Compute))
                Assert.Ignore($"Compute is unavailable on {SystemInfo.graphicsDeviceType}.");

            var asset = AssetDatabase.LoadAssetAtPath<ComputeShader>(ValidationShaderPath);
            Assert.That(asset, Is.Not.Null, $"Missing compute shader at {ValidationShaderPath}");

            using var context = new RayTracingContext(RayTracingBackend.Compute, LoadComputeResources());
            var shader = context.CreateRayTracingShader(asset);

            var triangle = new Mesh();
            try
            {
                triangle.vertices = new[]
                {
                    new Vector3(-1f, -1f, 0f),
                    new Vector3(1f, -1f, 0f),
                    new Vector3(0f, 1f, 0f),
                };
                triangle.triangles = new[] { 0, 1, 2 };

                using var bvh = context.CreateAccelerationStructure(
                    new AccelerationStructureOptions());

                test(bvh, shader, triangle);
            }
            finally
            {
                Object.DestroyImmediate(triangle);
            }
        }

        private static void AddTriangle(
            IRayTracingAccelStruct bvh, Mesh mesh, float z, uint instanceId, uint mask = 0xFF)
        {
            bvh.AddInstance(new MeshInstanceDesc(mesh)
            {
                localToWorldMatrix = Matrix4x4.Translate(new Vector3(0f, 0f, z)),
                instanceID = instanceId,
                mask = mask,
                enableTriangleCulling = false,
            });
        }

        private static Vector4 ValidationRay(
            float x = 0f, float maxDistance = 20f, uint mask = 0xFF, bool anyHit = false)
        {
            return new Vector4(x, maxDistance, mask, anyHit ? 1f : 0f);
        }

        private static Vector2[] TraceValidationRays(
            IRayTracingAccelStruct bvh, IRayTracingShader shader, params Vector4[] rays)
        {
            using var scratch = RayTracingHelper.CreateScratchBufferForBuildAndDispatch(
                bvh,
                shader,
                (uint)rays.Length,
                1,
                1);
            using var input = new GraphicsBuffer(GraphicsBuffer.Target.Structured, rays.Length, 4 * sizeof(float));
            using var output = new GraphicsBuffer(GraphicsBuffer.Target.Structured, rays.Length, 2 * sizeof(float));

            var results = Enumerable.Repeat(new Vector2(-999f, -999f), rays.Length).ToArray();
            input.SetData(rays);
            output.SetData(results);

            using var cmd = new CommandBuffer { name = "GURT release validation" };
            bvh.Build(cmd, scratch);
            shader.SetAccelerationStructure(cmd, "_TestScene", bvh);
            shader.SetBufferParam(cmd, Shader.PropertyToID("_ValidationRays"), input);
            shader.SetBufferParam(cmd, Shader.PropertyToID("_ValidationResults"), output);
            shader.Dispatch(cmd, scratch, (uint)rays.Length, 1, 1);
            Graphics.ExecuteCommandBuffer(cmd);
            output.GetData(results);

            return results;
        }

        private static void AssertValidationHit(
            Vector2 result, float expectedDistance, int expectedInstanceId, string message)
        {
            Assert.That(result.x, Is.EqualTo(expectedDistance).Within(0.001f), message);
            Assert.That(result.y, Is.EqualTo((float)expectedInstanceId), message);
        }
    }
}