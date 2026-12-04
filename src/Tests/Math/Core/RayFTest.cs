using Fusee.Math.Core;
using Xunit;

namespace Fusee.Tests.Math.Core
{
    public class RayFTest
    {
        [Fact]
        public void Constructor_SetsOrigin()
        {
            var ray = new RayF(new float3(1, 2, 3), new float3(0, 0, 1));

            Assert.Equal(new float3(1, 2, 3), ray.Origin);
        }

        [Fact]
        public void Constructor_NormalizesDirection()
        {
            var ray = new RayF(float3.Zero, new float3(0, 3, 0));

            Assert.Equal(new float3(0, 1, 0), ray.Direction);
        }

        [Fact]
        public void Direction_Setter_Normalizes()
        {
            var ray = new RayF(float3.Zero, new float3(1, 0, 0));

            ray.Direction = new float3(0, 4, 0);

            Assert.Equal(new float3(0, 1, 0), ray.Direction);
        }

        [Fact]
        public void Inverse_IsComponentwiseReciprocalOfDirection()
        {
            var ray = new RayF(float3.Zero, new float3(1, 2, 3));

            // The constructor normalizes the direction; the inverse must be the plain
            // per-component reciprocal 1 / direction, NOT a re-normalized vector.
            var dir = ray.Direction;
            var expected = new float3(1 / dir.x, 1 / dir.y, 1 / dir.z);

            Assert.Equal(expected, ray.Inverse);

            // 1 / direction is not unit length, which would be the case if it were normalized.
            Assert.NotEqual(1f, ray.Inverse.Length);
        }

        [Fact]
        public void Inverse_UpdatesAfterDirectionChange()
        {
            var ray = new RayF(float3.Zero, new float3(1, 0, 0));

            // Assigning Direction marks the cached inverse dirty; reading it must recompute.
            ray.Direction = new float3(1, 2, 3);

            var dir = ray.Direction;
            var expected = new float3(1 / dir.x, 1 / dir.y, 1 / dir.z);

            Assert.Equal(expected, ray.Inverse);
        }

        [Fact]
        public void PickingConstructor_Perspective_IdentityMatrices()
        {
            var ray = new RayF(float2.Zero, float4x4.Identity, float4x4.Identity, false);

            Assert.Equal(new float3(0, 0, 0), ray.Origin);
            Assert.Equal(new float3(0, 0, 1), ray.Direction);
        }

        [Fact]
        public void PickingConstructor_Orthographic_IdentityMatrices()
        {
            var ray = new RayF(float2.Zero, float4x4.Identity, float4x4.Identity, true);

            Assert.Equal(new float3(0, 0, -1), ray.Origin);
            Assert.Equal(new float3(0, 0, 1), ray.Direction);
        }
    }
}
