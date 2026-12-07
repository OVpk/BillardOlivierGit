using Unity.Mathematics;

namespace CustomPhysics2D
{
    internal static partial class CollisionDispatcher
    {
        public static bool TryGetContact(
            in ColliderData a, float2 posA,
            in ColliderData b, float2 posB,
            out Contact contact)
        {
            if (a.Shape > b.Shape)
            {
                bool hasHit = TryGetContactOrdered(in b, posB, in a, posA, out contact);
                if (hasHit) contact.Normal = -contact.Normal;
                return hasHit;
            }
            
            return TryGetContactOrdered(in a, posA, in b, posB, out contact);
        }
        
        public static bool CheckOverlapping(
            in ColliderData a, float2 posA,
            in ColliderData b, float2 posB)
        {
            if (a.Shape > b.Shape)
                return CheckOverlappingOrdered(in b, posB, in a, posA);
            
            return CheckOverlappingOrdered(in a, posA, in b, posB);
        }

        private static bool TryGetContactOrdered(
            in ColliderData a, float2 posA,
            in ColliderData b, float2 posB,
            out Contact contact)
        {
            switch (a.Shape, b.Shape)
            {
                case (ColliderShape.Circle, ColliderShape.Circle):
                    return CircleCollision.DetectCircleVsCircle(in a, posA, in b, posB, out contact);
                
                default:
                    contact = default;
                    return false;
            }
        }
        
        private static bool CheckOverlappingOrdered(
            in ColliderData a, float2 posA,
            in ColliderData b, float2 posB)
        {
            switch (a.Shape, b.Shape)
            {
                case (ColliderShape.Circle, ColliderShape.Circle):
                    return CircleCollision.OverlapCircleVsCircle(in a, posA, in b, posB);
                
                default:
                    return false;
            }
        }
        
        public static float2 GetHalfExtents(in ColliderData collider)
        {
            switch (collider.Shape)
            {
                case ColliderShape.Circle:
                    return CircleCollision.GetCircleHalfExtents(in collider);
                
                default:
                    return float2.zero;
            }
        }
        
        public static void ResolveBounds(ref PhysicsBody body, float2 boundsMin, float2 boundsMax)
        {
            float2 halfExtents = GetHalfExtents(in body.Collider);
            
            ResolveAxisBound(
                ref body.Position.x, ref body.Velocity,
                boundsMin.x + halfExtents.x, boundsMax.x - halfExtents.x,
                isX: true, body.Restitution);
            
            ResolveAxisBound(
                ref body.Position.y, ref body.Velocity,
                boundsMin.y + halfExtents.y, boundsMax.y - halfExtents.y,
                isX: false, body.Restitution);
        }
        
        private static void ResolveAxisBound(
            ref float pos, ref float2 vel,
            float min, float max,
            bool isX, float restitution)
        {
            float axisVel = isX ? vel.x : vel.y;
            
            if (pos < min)
            {
                pos = min;
                if (axisVel < 0f)
                {
                    if (isX) vel.x = -vel.x; else vel.y = -vel.y;
                    vel *= restitution;
                }
            }
            else if (pos > max)
            {
                pos = max;
                if (axisVel > 0f)
                {
                    if (isX) vel.x = -vel.x; else vel.y = -vel.y;
                    vel *= restitution;
                }
            }
        }
    }
}