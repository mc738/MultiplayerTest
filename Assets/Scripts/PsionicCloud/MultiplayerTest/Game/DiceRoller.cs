using System;
using Unity.Netcode;
using UnityEngine;

namespace DefaultNamespace
{
    public class DiceRoller : NetworkBehaviour
    {
        private int _activePlayer = 0;

        [SerializeField] private Dice dicePrefab;
        [SerializeField] private Transform target;
        [SerializeField] private float torque;

        private void Update()
        {
            //if (Input.GetKeyDown(KeyCode.Space))
            //{
            //    Debug.Log("LETS GO");
            //    SpawnRpc(target.position);
            //}
        }

        public event EventHandler<int> OnDiceRollComplete;
        
        [Rpc(SendTo.Server)]
        private void SpawnRpc(Vector3 pos)
        {
            Debug.Log("Rpc Spawned");
            var dice = Instantiate(dicePrefab, transform);
            dice.GetComponent<NetworkObject>().Spawn(true);
            dice.Roll(pos, torque, Test);
        }

        public void Spawn()
        {
            SpawnRpc(target.position);
        }

        private void Test(int result)
        {
            OnDiceRollComplete?.Invoke(this, result);
        }
    }
}