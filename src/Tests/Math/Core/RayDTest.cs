using Fusee.Math.Core;
using Xunit;

namespace Fusee.Tests.Math.Core
{
    public class RayDTest
    {
        [Fact]
        public void Constructor_SetsOrigin()
        {
            var ray = new RayD(new double3(1, 2, 3), new double3(0, 0, 1));

            Assert.Equal(new double3(1, 2, 3), ray.Origin);
        }

        [Fact]
        public void Constructor_NormalizesDirection()
        {
            var ray = new RayD(double3.Zero, new double3(0, 3, 0));

            Assert.Equal(new double3(0, 1, 0), ray.Direction);
        }

        [Fact]
        public void Direction_Setter_Normalizes()
        {
            var ray = new RayD(double3.Zero, new double3(1, 0, 0));

            ray.Direction = new double3(0, 4, 0);

            Assert.Equal(new double3(0, 1, 0), ray.Direction);
        }

        [Fact]
        public void Inverse_IsComponentwiseReciprocalOfDirection()
        {
            var ray = new RayD(double3.Zero, new double3(1, 2, 3));

            // The constructor normalizes the direction; the inverse must be the plain
            // per-component reciprocal 1 / direction, NOT a re-normalized vector.
            var dir = ray.Direction;
            var expected = new double3(1 / dir.x, 1 / dir.y, 1 / dir.z);

            Assert.Equal(expected, ray.Inverse);

            // 1 / direction is not unit length, which would be the case if it were normalized.
            Assert.NotEqual(1.0, ray.Inverse.Length);
        }

        [Fact]
        public void Inverse_UpdatesAfterDirectionChange()
        {
            var ray = new RayD(double3.Zero, new double3(1, 0, 0));

            // Assigning Direction marks the cached inverse dirty; reading it must recompute.
            ray.Direction = new double3(1, 2, 3);

            var dir = ray.Direction;
            var expected = new double3(1 / dir.x, 1 / dir.y, 1 / dir.z);

            Assert.Equal(expected, ray.Inverse);
        }

        [Fact]
        public void PickingConstructor_Perspective_IdentityMatrices()
        {
            var ray = new RayD(double2.Zero, double4x4.Identity, double4x4.Identity, false);

            Assert.Equal(new double3(0, 0, 0), ray.Origin);
            Assert.Equal(new double3(0, 0, 1), ray.Direction);
        }

        [Fact]
        public void PickingConstructor_Orthographic_IdentityMatrices()
        {
            var ray = new RayD(double2.Zero, double4x4.Identity, double4x4.Identity, true);

            Assert.Equal(new double3(0, 0, -1), ray.Origin);
            Assert.Equal(new double3(0, 0, 1), ray.Direction);
        }
    }
}
