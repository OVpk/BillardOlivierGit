using Unity.Mathematics;

namespace CustomPhysics2D
{
    internal static partial class CollisionDispatcher
    {
        private static class CircleCollision
        {
            public static bool DetectCircleVsCircle(
                in ColliderData a, float2 posA,
                in ColliderData b, float2 posB,
                out Contact contact)
            {
                float2 diff = posB - posA;
                float distSq = math.lengthsq(diff);
                float rSum = a.Params.Radius + b.Params.Radius;
                
                if (distSq >= rSum * rSum)
                {
                    contact = default;
                    return false;
                }
                
                float dist = math.sqrt(distSq);
                contact = new Contact
                {
                    Normal = dist > 1e-6f ? diff / dist : new float2(0f, 1f),
                    Penetration = rSum - dist
                };
                return true;
            }
            
            public static bool OverlapCircleVsCircle(
                in ColliderData a, float2 posA,
                in ColliderData b, float2 posB)
            {
                float rSum = a.Params.Radius + b.Params.Radius;
                return math.distancesq(posA, posB) < rSum * rSum;
            }
            
            public static float2 GetCircleHalfExtents(in ColliderData circle)
            {
                float r = circle.Params.Radius;
                return new float2(r, r);
            }
        }
    }
}