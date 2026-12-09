using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;

namespace CustomPhysics2D
{
    internal sealed class TriggerEventDispatcher
    {
        private HashSet<(CustomColider2D a, CustomColider2D b)> _previous = new();
        private HashSet<(CustomColider2D a, CustomColider2D b)> _current = new();
        private readonly List<(CustomColider2D a, CustomColider2D b)> _enterBuffer = new();
        private readonly List<(CustomColider2D a, CustomColider2D b)> _exitBuffer = new();

        public void Dispatch(NativeList<int2> triggerPairs, List<CustomColider2D> managed)
        {
            _current.Clear();
            _enterBuffer.Clear();
            _exitBuffer.Clear();
            
            for (int i = 0; i < triggerPairs.Length; i++)
            {
                var pair = MakePair(managed[triggerPairs[i].x], managed[triggerPairs[i].y]);
                if (_current.Add(pair) && !_previous.Contains(pair))
                    _enterBuffer.Add(pair);
            }
            
            foreach (var pair in _previous)
            {
                if (!_current.Contains(pair))
                    _exitBuffer.Add(pair);
            }

            (_previous, _current) = (_current, _previous);

            Notify(_enterBuffer, isEnter: true);
            Notify(_exitBuffer, isEnter: false);
        }

        public void RemoveCollider(CustomColider2D collider)
        {
            _previous.RemoveWhere(pair => pair.a == collider || pair.b == collider);
        }

        public void Clear()
        {
            _previous.Clear();
            _current.Clear();
            _enterBuffer.Clear();
            _exitBuffer.Clear();
        }
        
        private static (CustomColider2D a, CustomColider2D b) MakePair(CustomColider2D a, CustomColider2D b)
        {
            return a.GetInstanceID() <= b.GetInstanceID() ? (a, b) : (b, a);
        }
        
        private static void Notify(List<(CustomColider2D a, CustomColider2D b)> pairs, bool isEnter)
        {
            foreach (var (a, b) in pairs)
            {
                if (a == null || b == null) continue;
                Invoke(a, b, isEnter);
                Invoke(b, a, isEnter);
            }
        }
        
        private static void Invoke(CustomColider2D target, CustomColider2D other, bool isEnter)
        {
            if (!target.isActiveAndEnabled) return;
            
            if (isEnter)
                target.NotifyTriggerEnter(other);
            else
                target.NotifyTriggerExit(other);
        }
    }
}