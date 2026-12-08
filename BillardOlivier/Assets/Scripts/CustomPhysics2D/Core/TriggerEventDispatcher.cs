using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;

namespace CustomPhysics2D
{
    internal sealed class TriggerEventDispatcher
    {
        private readonly struct ColliderPair : IEquatable<ColliderPair>
        {
            public readonly CustomCollider2D A;
            public readonly CustomCollider2D B;

            public ColliderPair(CustomCollider2D first, CustomCollider2D second)
            {
                if (first.GetInstanceID() <= second.GetInstanceID())
                {
                    A = first;
                    B = second;
                }
                else
                {
                    A = second;
                    B = first;
                }
            }

            public bool Equals(ColliderPair other) => A == other.A && B == other.B;
            public override bool Equals(object obj) => obj is ColliderPair other && Equals(other);
            public override int GetHashCode() => HashCode.Combine(A, B);
        }

        private HashSet<ColliderPair> _previous = new();
        private HashSet<ColliderPair> _current = new();
        private readonly List<ColliderPair> _enterBuffer = new();
        private readonly List<ColliderPair> _stayBuffer = new();
        private readonly List<ColliderPair> _exitBuffer = new();

        public void Dispatch(NativeList<int2> triggerPairs, List<CustomCollider2D> managed)
        {
            _current.Clear();
            for (int i = 0; i < triggerPairs.Length; i++)
            {
                int2 pair = triggerPairs[i];
                _current.Add(new ColliderPair(managed[pair.x], managed[pair.y]));
            }

            _enterBuffer.Clear();
            _stayBuffer.Clear();
            _exitBuffer.Clear();

            foreach (var p in _current)
                (_previous.Contains(p) ? _stayBuffer : _enterBuffer).Add(p);

            foreach (var p in _previous)
                if (!_current.Contains(p)) _exitBuffer.Add(p);
            
            (_previous, _current) = (_current, _previous);

            NotifyPairs(_enterBuffer, static (a, b) => a.NotifyTriggerEnter(b));
            NotifyPairs(_stayBuffer,  static (a, b) => a.NotifyTriggerStay(b));
            NotifyPairs(_exitBuffer,  static (a, b) => a.NotifyTriggerExit(b));
        }

        public void RemoveCollider(CustomCollider2D col)
        {
            _previous.RemoveWhere(p => p.A == col || p.B == col);
        }

        public void Clear()
        {
            _previous.Clear();
            _current.Clear();
            _enterBuffer.Clear();
            _stayBuffer.Clear();
            _exitBuffer.Clear();
        }

        private static void NotifyPairs(
            List<ColliderPair> pairs,
            Action<CustomCollider2D, CustomCollider2D> notify)
        {
            for (int i = 0; i < pairs.Count; i++)
            {
                var p = pairs[i];
                if (p.A == null || p.B == null) continue;

                if (p.A.isActiveAndEnabled) notify(p.A, p.B);
                if (p.B.isActiveAndEnabled) notify(p.B, p.A);
            }
        }
    }
}