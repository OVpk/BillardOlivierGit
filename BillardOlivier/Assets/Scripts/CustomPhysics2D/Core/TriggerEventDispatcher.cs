using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;

namespace CustomPhysics2D
{
    internal sealed class TriggerEventDispatcher
    {
        private HashSet<(CustomColider2D a, CustomColider2D b)> previous = new();
        private HashSet<(CustomColider2D a, CustomColider2D b)> current = new();
        private readonly List<(CustomColider2D a, CustomColider2D b)> enterBuffer = new();
        private readonly List<(CustomColider2D a, CustomColider2D b)> exitBuffer = new();

        public void Dispatch(NativeList<int2> triggerPairs, List<CustomColider2D> managedColliders)
        {
            current.Clear();
            enterBuffer.Clear();
            exitBuffer.Clear();
            
            for (int i = 0; i < triggerPairs.Length; i++)
            {
                var pair = MakePair(managedColliders[triggerPairs[i].x], managedColliders[triggerPairs[i].y]);
                if (current.Add(pair) && !previous.Contains(pair))
                    enterBuffer.Add(pair);
            }
            
            foreach (var pair in previous)
            {
                if (!current.Contains(pair))
                    exitBuffer.Add(pair);
            }

            (previous, current) = (current, previous);

            Notify(enterBuffer, isEnter: true);
            Notify(exitBuffer, isEnter: false);
        }

        public void RemoveCollider(CustomColider2D collider)
        {
            previous.RemoveWhere(pair => pair.a == collider || pair.b == collider);
        }

        public void Clear()
        {
            previous.Clear();
            current.Clear();
            enterBuffer.Clear();
            exitBuffer.Clear();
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