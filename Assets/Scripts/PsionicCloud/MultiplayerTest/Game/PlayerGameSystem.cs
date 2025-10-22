using Unity.Netcode;
using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerGameSystem : NetworkBehaviour
    {
        private ulong _playerId;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                Debug.Log("Attempting to HACKK!!");
                ServerGameSystem.Instance.HAXX();
                Debug.Log($"Result: {ServerGameSystem.Instance.GetMessage()}");
            }

            if (Input.GetKeyDown(KeyCode.I))
            {
                Debug.Log($"Info: {ServerGameSystem.Instance.GetMessage()}");
            }

            if (Input.GetKeyDown(KeyCode.Return))
            {
                Debug.Log($"Attempting to end turn");
                ServerGameSystem.Instance.SwitchTurnRpc((int)_playerId);
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                ServerGameSystem.Instance.RollDiceRpc((int)_playerId);
            }
        }

        public override void OnNetworkSpawn()
        {
            _playerId = NetworkManager.Singleton.LocalClientId;
            ServerGameSystem.Instance.ActivePlayerId.OnValueChanged += (value, newValue) =>
            {
                Debug.Log($"Old: {value}; New: {newValue}");
            };

            ServerGameSystem.Instance.gamesPlayed.OnValueChanged += (value, newValue) =>
            {
                Debug.Log($"A game has ended. Gamed Player: {newValue}");
            };
            
            Debug.Log($"Spawned {_playerId}");
        }
    }
}