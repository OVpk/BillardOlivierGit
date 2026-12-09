using System.Collections.Generic;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace CustomPhysics2D
{
    internal static class PhysicsPlayerLoop
    {
        private struct CustomPhysicsUpdate { } // sert juste à signer notre système 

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
            PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop(); // on copie l'ensemble des systèmes executés par la player loop

            for (int i = 0; i < root.subSystemList.Length; i++)
            {
                if (root.subSystemList[i].type != typeof(FixedUpdate)) continue; // on cherche le FixedUpdate
                
                List<PlayerLoopSystem> list = new List<PlayerLoopSystem>(root.subSystemList[i].subSystemList); // on récupére l'ensemble des sytèmes executés par FixedUpdate
                list.RemoveAll(system => system.type == typeof(CustomPhysicsUpdate)); // on évite de dupliquer par accident notre physique
                
                if (active && stepCallback != null)
                {
                    list.Add(new PlayerLoopSystem // on ajoute notre delegate à la liste des systèmes à executer (en la signant)
                    {
                        type = typeof(CustomPhysicsUpdate),
                        updateDelegate = stepCallback
                    });
                }

                root.subSystemList[i].subSystemList = list.ToArray(); // on met à jour notre copie
                break;
            }

            PlayerLoop.SetPlayerLoop(root); // on injecte notre version modifiée dans la PlayerLoop executé par Unity
        }
    }
}