using System.Collections.Generic;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace CustomPhysics2D
{
    internal static class PhysicsPlayerLoop
    {
        private struct CustomPhysicsUpdate { }

        public static void Register(PlayerLoopSystem.UpdateFunction stepCallback)
        {
            SetActive(true, stepCallback);
        }

        public static void Unregister()
        {
            SetActive(false, null);
        }

        private static void SetActive(bool active, PlayerLoopSystem.UpdateFunction stepCallback)
        {
            PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();

            for (int i = 0; i < root.subSystemList.Length; i++)
            {
                if (root.subSystemList[i].type != typeof(FixedUpdate)) continue;

                var list = new List<PlayerLoopSystem>(root.subSystemList[i].subSystemList);
                list.RemoveAll(s => s.type == typeof(CustomPhysicsUpdate));

                if (active && stepCallback != null)
                {
                    list.Add(new PlayerLoopSystem
                    {
                        type = typeof(CustomPhysicsUpdate),
                        updateDelegate = stepCallback
                    });
                }

                root.subSystemList[i].subSystemList = list.ToArray();
                break;
            }

            PlayerLoop.SetPlayerLoop(root);
        }
    }
}