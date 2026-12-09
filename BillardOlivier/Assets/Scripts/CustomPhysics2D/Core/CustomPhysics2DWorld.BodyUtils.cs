using Unity.Mathematics;
using UnityEngine;

namespace CustomPhysics2D
{
    internal static partial class CustomPhysics2DWorld
    {
        internal static void UpdateCollider(CustomCollider2D col)
        {
            if (!IsValidIndex(col.BodyIndex)) return;

            PhysicsBody b = _bodies[col.BodyIndex];
            b.Collider = col.BuildColliderData();
            b.IsTrigger = (byte)(col.IsTrigger ? 1 : 0);
            _bodies[col.BodyIndex] = b;
        }

        internal static void UpdateRigidbody(int index, CustomRigidbody2D rb)
        {
            if (!IsValidIndex(index)) return;

            bool isDynamic = rb != null && rb.enabled;
            PhysicsBody b = _bodies[index];
            b.InvMass = isDynamic ? 1f / Mathf.Max(0.001f, rb.Mass) : 0f;
            b.Restitution = isDynamic ? rb.Restitution : 1f;
            if (!isDynamic) b.Velocity = float2.zero;
            _bodies[index] = b;
        }

        internal static bool IsMoving(int index)
        {
            return IsValidIndex(index) && math.lengthsq(_bodies[index].Velocity) > 0f;
        }

        internal static void SetVelocityWorld(int index, Vector3 worldVelocity)
        {
            if (_settings == null || !IsValidIndex(index)) return;

            PhysicsBody b = _bodies[index];
            if (b.InvMass == 0f) return;

            Vector2 v2 = _settings.WorldToPlane(worldVelocity);
            b.Velocity = new float2(v2.x, v2.y);
            _bodies[index] = b;
        }

        internal static void Teleport(int index, Vector3 worldPosition, bool resetVelocity)
        {
            if (_settings == null || !IsValidIndex(index)) return;

            Vector2 pos2D = _settings.WorldToPlane(worldPosition);
            PhysicsBody b = _bodies[index];
            b.Position = new float2(pos2D.x, pos2D.y);
            if (resetVelocity) b.Velocity = float2.zero;
            _bodies[index] = b;

            _managed[index].transform.position = worldPosition;
        }

        private static bool IsValidIndex(int index) =>
            _bodies.IsCreated && index >= 0 && index < _bodies.Length;
    }
}