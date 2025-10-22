using NUnit.Framework.Internal;
using Unity.Netcode;
using UnityEngine;

namespace DefaultNamespace
{
    public class ServerGameSystem : NetworkBehaviour
    {
        private int _player1Result;
        private int _player2Result;

        private bool _busy = false;

        public NetworkVariable<int> player1Wins = new NetworkVariable<int>(0);
        public NetworkVariable<int> player2Wins = new NetworkVariable<int>(0);
        public NetworkVariable<int> gamesPlayed = new NetworkVariable<int>(0);

        private NetworkVariable<int> _message = new NetworkVariable<int>(42);

        public NetworkVariable<int> ActivePlayerId = new NetworkVariable<int>(0);


        [SerializeField] private DiceRoller diceRoller;

        public static ServerGameSystem Instance { get; private set; }

        public override void OnNetworkSpawn()
        {
            diceRoller.OnDiceRollComplete += DiceRoller_OnDiceRollComplete;
        }

        private void Awake()
        {
            Instance = this;
        }

        public void HAXX()
        {
            Debug.Log("NO");
            _message.Value = 69;
        }

        public int GetMessage()
        {
            return _message.Value;
        }

        [Rpc(SendTo.Server)]
        public void SwitchTurnRpc(int playerId)
        {
            if (ActivePlayerId.Value == playerId)
            {
                Debug.Log($"SwitchTurn: {playerId}");
                ActivePlayerId.Value = playerId == 0 ? 1 : 0;
                Debug.Log("Turn switched");
            }
        }

        [Rpc(SendTo.Server)]
        public void RollDiceRpc(int playerId)
        {
            if (_busy) return;
            
            if (ActivePlayerId.Value == playerId)
            {
                diceRoller.Spawn();
                _busy = true;
            }
        }

        private void DiceRoller_OnDiceRollComplete(object sender, int e)
        {
            if (ActivePlayerId.Value == 0)
            {
                _player1Result = e;
                ActivePlayerId.Value = 1;
            }
            else
            {
                _player2Result = e;
                
                if (_player1Result > _player2Result)
                {
                    Debug.Log($"Player 1 wins!");
                    player1Wins.Value += 1;
                }

                else if (_player1Result < _player2Result)
                {
                    Debug.Log($"Player 2 wins!");
                    player2Wins.Value += 1;
                }

                gamesPlayed.Value += 1;

                // Reset
                _player1Result = 0;
                _player2Result = 0;
                
                ActivePlayerId.Value = 0;
            }

            _busy = false;
        }
    }
}