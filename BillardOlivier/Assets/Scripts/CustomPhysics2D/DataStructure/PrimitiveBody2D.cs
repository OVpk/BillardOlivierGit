using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace CustomPhysics2D
{
    internal enum ColliderShape : byte
    {
        Circle = 0
    }
    
    [StructLayout(LayoutKind.Explicit)]
    internal struct ShapeParameters //Equivalent d'une union en C++, on supperpose les parametres en mémoire mais on traite differement selon la forme
    {
        [FieldOffset(0)] public float Radius;
    }
    
    internal struct ColliderData
    {
        public ColliderShape Shape;
        public ShapeParameters Params;

        public static ColliderData CreateCircle(float radius) => new ColliderData
        {
            Shape = ColliderShape.Circle,
            Params = new ShapeParameters { Radius = radius }
        };
    }
    
    internal struct PhysicsBody //c'est cette structure qui sera manipulé par le moteur physique
    {
        public float2 Position;
        public float2 Velocity;
        public float InvMass; //masse inversé pour simplifier les calculs (pas de division)
        public float Restitution;
        public ColliderData Collider;
        public byte IsTrigger;
    }
    
    internal struct Contact
    {
        public float2 Normal;
        public float Penetration;
    }
}