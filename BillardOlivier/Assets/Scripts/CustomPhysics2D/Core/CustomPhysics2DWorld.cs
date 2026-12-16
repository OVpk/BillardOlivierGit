using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace CustomPhysics2D
{
    internal static partial class CustomPhysics2DWorld
    {
        private static CustomPhysics2DSettings settings;
        private static NativeList<PhysicsBody> bodies;
        private static NativeList<int2> triggerPairs;
        private static TransformAccessArray transformsAccess;
        private static readonly List<CustomColider2D> managedColliders = new();
        private static readonly TriggerEventDispatcher triggerDispatcher = new();

        public static SimulationPlane GetSimulationPlane()
        {
            if (settings == null)
                settings = Resources.Load<CustomPhysics2DSettings>("CustomPhysics2DSettings");
            
            return settings != null ? settings.simulationPlane : SimulationPlane.XZ;
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            Shutdown();

            settings = LoadSettings();
            bodies = new NativeList<PhysicsBody>(64, Allocator.Persistent);
            triggerPairs = new NativeList<int2>(32, Allocator.Persistent);
            transformsAccess = new TransformAccessArray(64);

            PhysicsPlayerLoop.Register(Step);
            Application.quitting += Shutdown;
        }

        private static void Shutdown()
        {
            Application.quitting -= Shutdown;
            PhysicsPlayerLoop.Unregister();

            if (bodies.IsCreated) bodies.Dispose();
            if (triggerPairs.IsCreated) triggerPairs.Dispose();
            if (transformsAccess.isCreated) transformsAccess.Dispose();

            managedColliders.Clear();
            triggerDispatcher.Clear();
        }
        
        public static void Register(CustomColider2D collider, CustomRigidbody2D rb)
        {
            if (!bodies.IsCreated || collider.BodyIndex != -1) return;

            bool isDynamic = rb != null && rb.enabled;
            collider.BodyIndex = bodies.Length;
            managedColliders.Add(collider);
            transformsAccess.Add(collider.transform);

            Vector2 pos2D = settings.WorldToPlane(collider.transform.position);
            bodies.Add(new PhysicsBody
            {
                Position = new float2(pos2D.x, pos2D.y),
                Velocity = float2.zero,
                InvMass = isDynamic ? 1f / Mathf.Max(0.001f, rb.Mass) : 0f,
                Restitution = isDynamic ? rb.Restitution : 1f,
                LinearDamping = isDynamic ? Mathf.Max(0f, rb.LinearDamping) : 0f,
                Collider = collider.ConvertComponentToData(),
                IsTrigger = (byte)(collider.IsTrigger ? 1 : 0)
            });
        }

        public static void Unregister(CustomColider2D collider)
        {
            if (!IsValidIndex(collider.BodyIndex)) return;

            int index = collider.BodyIndex;
            int last = bodies.Length - 1;

            bodies.RemoveAtSwapBack(index);
            transformsAccess.RemoveAtSwapBack(index);

            if (index != last)
            {
                managedColliders[index] = managedColliders[last];
                managedColliders[index].BodyIndex = index;
            }

            managedColliders.RemoveAt(last);
            collider.BodyIndex = -1;

            triggerDispatcher.RemoveCollider(collider);
        }

        private static void Step()
        {
            if (!bodies.IsCreated || bodies.Length == 0) return;

            triggerPairs.Clear();

            JobHandle stepHandle = SchedulePhysicsStep();
            JobHandle syncHandle = ScheduleTransformSync(stepHandle);
            syncHandle.Complete();

            triggerDispatcher.Dispatch(triggerPairs, managedColliders);
        }

        private static JobHandle SchedulePhysicsStep()
        {
            float2 center = new float2(settings.simulationCenter.x, settings.simulationCenter.y);
            float2 halfSize = new float2(settings.simulationSize.x * 0.5f, settings.simulationSize.y * 0.5f);
            
            return new PhysicsStepJob
            {
                Bodies = bodies.AsArray(),
                TriggerPairs = triggerPairs,
                Gravity = new float2(settings.gravity.x, settings.gravity.y),
                DeltaTime = Time.fixedDeltaTime,
                Iterations = settings.iterations,
                StopSpeedSq = settings.stopSpeed * settings.stopSpeed,
                UseBounds = settings.useSimulationBounds,
                BoundsMin = center - halfSize,
                BoundsMax = center + halfSize
            }.Schedule();
        }

        private static JobHandle ScheduleTransformSync(JobHandle dependency)
        {
            return new SyncTransformsJob
            {
                Bodies = bodies.AsArray(),
                Plane = settings.simulationPlane
            }.Schedule(transformsAccess, dependency);
        }

        private static CustomPhysics2DSettings LoadSettings()
        {
            CustomPhysics2DSettings loaded = Resources.Load<CustomPhysics2DSettings>("CustomPhysics2DSettings");
            return loaded != null ? loaded : ScriptableObject.CreateInstance<CustomPhysics2DSettings>();
        }
    }
}