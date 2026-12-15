using Unity.Mathematics;
using UnityEngine;

namespace CustomPhysics2D
{
    internal static partial class CustomPhysics2DWorld
    {
        internal static void UpdateCollider(CustomColider2D collider)
        {
            if (!IsValidIndex(collider.BodyIndex)) return;

            PhysicsBody body = bodies[collider.BodyIndex];
            body.Collider = collider.ConvertComponentToData();
            body.IsTrigger = (byte)(collider.IsTrigger ? 1 : 0);
            bodies[collider.BodyIndex] = body;
        }

        internal static void UpdateRigidbody(int index, CustomRigidbody2D rb)
        {
            if (!IsValidIndex(index)) return;

            bool isDynamic = rb != null && rb.enabled;
            PhysicsBody body = bodies[index];
            body.InvMass = isDynamic ? 1f / Mathf.Max(0.001f, rb.Mass) : 0f;
            body.Restitution = isDynamic ? rb.Restitution : 1f;
            body.LinearDamping = isDynamic ? Mathf.Max(0f, rb.LinearDamping) : 0f;
            if (!isDynamic) body.Velocity = float2.zero;
            bodies[index] = body;
        }

        internal static bool IsMoving(int index)
        {
            return IsValidIndex(index) && math.lengthsq(bodies[index].Velocity) > 0f;
        }

        internal static void SetVelocityWorld(int index, Vector3 worldVelocity)
        {
            if (settings == null || !IsValidIndex(index)) return;

            PhysicsBody body = bodies[index];
            if (body.InvMass == 0f) return;
            
            Vector2 velocity2D = settings.WorldToPlane(worldVelocity);
            body.Velocity = new float2(velocity2D.x, velocity2D.y);
            bodies[index] = body;
        }

        internal static void Teleport(int index, Vector3 worldPosition, bool resetVelocity)
        {
            if (settings == null || !IsValidIndex(index)) return;

            Vector2 pos2D = settings.WorldToPlane(worldPosition);
            PhysicsBody body = bodies[index];
            body.Position = new float2(pos2D.x, pos2D.y);
            if (resetVelocity) body.Velocity = float2.zero;
            bodies[index] = body;

            managedColliders[index].transform.position = worldPosition;
        }
        
        private static bool IsValidIndex(int index) => bodies.IsCreated && index >= 0 && index < bodies.Length;
    }
}