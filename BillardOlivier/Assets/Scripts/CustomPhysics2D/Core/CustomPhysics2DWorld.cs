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
        private static CustomPhysics2DSettings _settings;
        private static NativeList<PhysicsBody> _bodies;
        private static NativeList<int2> _triggerPairs;
        private static TransformAccessArray _transforms;
        private static readonly List<CustomCollider2D> _managed = new();
        private static readonly TriggerEventDispatcher _triggers = new();

        public static SimulationPlane GetSimulationPlane()
        {
            if (_settings == null)
                _settings = Resources.Load<CustomPhysics2DSettings>("CustomPhysics2DSettings");

            return _settings != null ? _settings.simulationPlane : SimulationPlane.XZ;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            Shutdown();

            _settings = LoadSettings();
            _bodies = new NativeList<PhysicsBody>(64, Allocator.Persistent);
            _triggerPairs = new NativeList<int2>(32, Allocator.Persistent);
            _transforms = new TransformAccessArray(64);

            PhysicsPlayerLoop.Register(Step);
            Application.quitting += Shutdown;
        }

        private static void Shutdown()
        {
            Application.quitting -= Shutdown;
            PhysicsPlayerLoop.Unregister();

            if (_bodies.IsCreated) _bodies.Dispose();
            if (_triggerPairs.IsCreated) _triggerPairs.Dispose();
            if (_transforms.isCreated) _transforms.Dispose();

            _managed.Clear();
            _triggers.Clear();
        }

        public static void Register(CustomCollider2D col, CustomRigidbody2D rb)
        {
            if (!_bodies.IsCreated || col.BodyIndex != -1) return;

            bool isDynamic = rb != null && rb.enabled;
            col.BodyIndex = _bodies.Length;
            _managed.Add(col);
            _transforms.Add(col.transform);

            Vector2 pos2D = _settings.WorldToPlane(col.transform.position);
            _bodies.Add(new PhysicsBody
            {
                Position = new float2(pos2D.x, pos2D.y),
                Velocity = float2.zero,
                InvMass = isDynamic ? 1f / Mathf.Max(0.001f, rb.Mass) : 0f,
                Restitution = isDynamic ? rb.Restitution : 1f,
                Collider = col.BuildColliderData(),
                IsTrigger = (byte)(col.IsTrigger ? 1 : 0)
            });
        }

        public static void Unregister(CustomCollider2D col)
        {
            if (!IsValidIndex(col.BodyIndex)) return;

            int idx = col.BodyIndex;
            int last = _bodies.Length - 1;

            _bodies.RemoveAtSwapBack(idx);
            _transforms.RemoveAtSwapBack(idx);

            if (idx != last)
            {
                _managed[idx] = _managed[last];
                _managed[idx].BodyIndex = idx;
            }

            _managed.RemoveAt(last);
            col.BodyIndex = -1;

            _triggers.RemoveCollider(col);
        }

        private static void Step()
        {
            if (!_bodies.IsCreated || _bodies.Length == 0) return;

            _triggerPairs.Clear();

            JobHandle stepHandle = SchedulePhysicsStep();
            JobHandle syncHandle = ScheduleTransformSync(stepHandle);
            syncHandle.Complete();

            _triggers.Dispatch(_triggerPairs, _managed);
        }

        private static JobHandle SchedulePhysicsStep()
        {
            float2 center = new float2(_settings.simulationCenter.x, _settings.simulationCenter.y);
            float2 halfSize = new float2(_settings.simulationSize.x * 0.5f, _settings.simulationSize.y * 0.5f);

            return new PhysicsStepJob
            {
                Bodies = _bodies.AsArray(),
                TriggerPairs = _triggerPairs,
                Gravity = new float2(_settings.gravity.x, _settings.gravity.y),
                DeltaTime = Time.fixedDeltaTime,
                Iterations = _settings.iterations,
                StopSpeedSq = _settings.stopSpeed * _settings.stopSpeed,
                UseBounds = _settings.useSimulationBounds,
                BoundsMin = center - halfSize,
                BoundsMax = center + halfSize
            }.Schedule();
        }

        private static JobHandle ScheduleTransformSync(JobHandle dependency)
        {
            return new SyncTransformsJob
            {
                Bodies = _bodies.AsArray(),
                Plane = _settings.simulationPlane
            }.Schedule(_transforms, dependency);
        }

        private static CustomPhysics2DSettings LoadSettings()
        {
            var loaded = Resources.Load<CustomPhysics2DSettings>("CustomPhysics2DSettings");
            return loaded != null ? loaded : ScriptableObject.CreateInstance<CustomPhysics2DSettings>();
        }
    }
}