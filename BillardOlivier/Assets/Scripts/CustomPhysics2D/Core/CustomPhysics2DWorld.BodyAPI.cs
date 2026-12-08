using Unity.Mathematics;
using UnityEngine;

namespace CustomPhysics2D
{
    internal static partial class CustomPhysics2DWorld
    {
        public static void UpdateCollider(CustomCollider2D col)
        {
            if (!IsValidIndex(col.BodyIndex)) return;

            PhysicsBody b = _bodies[col.BodyIndex];
            b.Collider = col.BuildColliderData();
            b.IsTrigger = (byte)(col.IsTrigger ? 1 : 0);
            _bodies[col.BodyIndex] = b;
        }

        public static void UpdateRigidbody(int index, CustomRigidbody2D rb)
        {
            if (!IsValidIndex(index)) return;

            bool isDynamic = rb != null && rb.enabled;
            PhysicsBody b = _bodies[index];
            b.InvMass = isDynamic ? 1f / Mathf.Max(0.001f, rb.Mass) : 0f;
            b.Restitution = isDynamic ? rb.Restitution : 1f;
            if (!isDynamic) b.Velocity = float2.zero;
            _bodies[index] = b;
        }

        public static Vector2 GetVelocity(int index)
        {
            if (!IsValidIndex(index)) return Vector2.zero;
            float2 v = _bodies[index].Velocity;
            return new Vector2(v.x, v.y);
        }

        public static Vector3 GetWorldVelocity(int index)
        {
            if (_settings == null || !IsValidIndex(index)) return Vector3.zero;
            return _settings.PlaneToWorld(GetVelocity(index), 0f);
        }

        public static void SetVelocity(int index, Vector2 planeVelocity)
        {
            if (!IsValidIndex(index)) return;

            PhysicsBody b = _bodies[index];
            if (b.InvMass == 0f) return;

            b.Velocity = new float2(planeVelocity.x, planeVelocity.y);
            _bodies[index] = b;
        }

        public static void SetVelocityWorld(int index, Vector3 worldVelocity)
        {
            if (_settings == null) return;
            SetVelocity(index, _settings.WorldToPlane(worldVelocity));
        }

        public static void AddImpulse(int index, Vector2 planeImpulse)
        {
            if (!IsValidIndex(index)) return;

            PhysicsBody b = _bodies[index];
            if (b.InvMass == 0f) return;

            b.Velocity += new float2(planeImpulse.x, planeImpulse.y) * b.InvMass;
            _bodies[index] = b;
        }

        public static void Teleport(int index, Vector3 worldPosition, bool resetVelocity)
        {
            if (!IsValidIndex(index)) return;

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