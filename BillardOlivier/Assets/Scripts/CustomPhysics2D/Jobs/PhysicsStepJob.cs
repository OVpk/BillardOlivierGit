using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace CustomPhysics2D
{
    [BurstCompile]
    internal struct PhysicsStepJob : IJob
    {
        public NativeArray<PhysicsBody> Bodies;
        public NativeList<int2> TriggerPairs;

        public float2 Gravity;
        public float DeltaTime;
        public int Iterations;
        public float StopSpeedSq;

        public bool UseBounds;
        public float2 BoundsMin;
        public float2 BoundsMax;

        public void Execute()
        {
            Integrate();

            for (int iteration = 0; iteration < Iterations; iteration++)
            {
                ResolveCollisions();
                if (UseBounds) ResolveBounds();
            }

            ApplyStopThreshold();
            DetectTriggers();
        }

        private void Integrate()
        {
            for (int i = 0; i < Bodies.Length; i++)
            {
                PhysicsBody body = Bodies[i];
                if (body.InvMass == 0f) continue; // si objet statique -> (1/masse infini) tend vers 0

                body.Velocity += Gravity * DeltaTime;
                body.Position += body.Velocity * DeltaTime;
                Bodies[i] = body;
            }
        }

        private void ResolveCollisions()
        {
            int count = Bodies.Length;

            for (int i = 0; i < count; i++)
            {
                PhysicsBody a = Bodies[i];
                if (a.IsTrigger != 0) continue;

                for (int j = i + 1; j < count; j++)
                {
                    PhysicsBody b = Bodies[j];
                    if (b.IsTrigger != 0) continue;
                    if (a.InvMass == 0f && b.InvMass == 0f) continue;

                    if (CollisionDispatcher.TryGetContact(in a.Collider, a.Position, in b.Collider, b.Position, out Contact contact))
                    {
                        ResolveContact(ref a, ref b, in contact);
                        Bodies[i] = a;
                        Bodies[j] = b;
                    }
                }
            }
        }

        private void ResolveBounds()
        {
            for (int i = 0; i < Bodies.Length; i++)
            {
                PhysicsBody b = Bodies[i];
                if (b.InvMass == 0f || b.IsTrigger != 0) continue;

                CollisionDispatcher.ResolveBounds(ref b, BoundsMin, BoundsMax);
                Bodies[i] = b;
            }
        }

        private void ApplyStopThreshold()
        {
            for (int i = 0; i < Bodies.Length; i++)
            {
                PhysicsBody b = Bodies[i];
                if (b.InvMass == 0f) continue;

                if (math.lengthsq(b.Velocity) < StopSpeedSq)
                {
                    b.Velocity = float2.zero;
                    Bodies[i] = b;
                }
            }
        }

        private void DetectTriggers()
        {
            TriggerPairs.Clear();
            int count = Bodies.Length;

            for (int i = 0; i < count; i++)
            {
                PhysicsBody a = Bodies[i];

                for (int j = i + 1; j < count; j++)
                {
                    PhysicsBody b = Bodies[j];

                    if (a.IsTrigger == 0 && b.IsTrigger == 0) continue;
                    if (a.InvMass == 0f && b.InvMass == 0f) continue;

                    if (CollisionDispatcher.CheckOverlapping(in a.Collider, a.Position, in b.Collider, b.Position))
                    {
                        TriggerPairs.Add(new int2(i, j));
                    }
                }
            }
        }

        private static void ResolveContact(ref PhysicsBody a, ref PhysicsBody b, in Contact contact)
        {
            float invMassSum = a.InvMass + b.InvMass;
            if (invMassSum <= 0f) return;
            
            // On déduit de la loi de Newton sur la dynamique que -> distance = (force * temps au carré) * (1/masse)
            // A et B subissent ici la meme force (principe action-réaction) sur le meme lapse de temps (durée d'une frame)
            // Donc on simplifie -> distance = k * (1/masse) avec k une constante commune à A et B
            // penetration = distanceA + distanceB = k*(1/masseA) + k*(1/masseB) = k(1/masseA + 1/masseB)
            // Donc, k = penetration / (1/masseA + 1/masseB)

            float k = contact.Penetration / invMassSum;
            float distA = k * a.InvMass;
            float distB = k * b.InvMass;
            
            a.Position -= contact.Normal * distA;
            b.Position += contact.Normal * distB;

            float vn = math.dot(b.Velocity - a.Velocity, contact.Normal);
            if (vn < 0f)
            {
                float e = math.min(a.Restitution, b.Restitution);
                float jImpulse = -(1f + e) * vn / invMassSum;

                float2 impulse = jImpulse * contact.Normal;
                a.Velocity -= impulse * a.InvMass;
                b.Velocity += impulse * b.InvMass;
            }
        }
    }
}