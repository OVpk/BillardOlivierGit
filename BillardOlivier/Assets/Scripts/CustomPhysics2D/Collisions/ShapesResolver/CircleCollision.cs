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
                float radiusSum = a.Params.Radius + b.Params.Radius;
                
                if (distSq >= radiusSum * radiusSum)
                {
                    contact = default;
                    return false;
                }
                
                float distance = math.sqrt(distSq);
                contact = new Contact
                {
                    Normal = distance > 1e-6f ? diff / distance : new float2(0f, 1f), // sécurité pour éviter la division par 0
                    Penetration = radiusSum - distance
                };
                return true;
            }
            
            public static bool OverlapCircleVsCircle(
                in ColliderData a, float2 posA,
                in ColliderData b, float2 posB)
            {
                float radiusSum = a.Params.Radius + b.Params.Radius;
                return math.distancesq(posA, posB) < radiusSum * radiusSum;
            }
            
            public static float2 GetCircleHalfExtents(in ColliderData circle)
            {
                float radius = circle.Params.Radius;
                return new float2(radius, radius);
            }
        }
    }
}