using System.Collections.Generic;
using Breachline.Data;
using Breachline.Player;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Core
{
    public class RoundManager : NetworkBehaviour
    {
        [SerializeField] private GameModeConfigSO config;
        [SerializeField] private List<Transform> attackerSpawns = new();
        [SerializeField] private List<Transform> defenderSpawns = new();
        [SerializeField] private ObjectiveDevice objectiveDevice;

        public NetworkVariable<RoundState> CurrentState = new(RoundState.Warmup);
        public NetworkVariable<float> PhaseTimeRemaining = new(0f);
        public NetworkVariable<int> AttackRoundWins = new(0);
        public NetworkVariable<int> DefendRoundWins = new(0);

        private float phaseEndTime;

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                StartPrepPhase();
            }
        }

        private void Update()
        {
            if (!IsServer || CurrentState.Value == RoundState.Warmup)
            {
                return;
            }

            PhaseTimeRemaining.Value = Mathf.Max(0f, phaseEndTime - Time.time);

            if (Time.time >= phaseEndTime)
            {
                AdvanceByTimer();
            }
        }

        private void StartPrepPhase()
        {
            CurrentState.Value = RoundState.Prep;
            phaseEndTime = Time.time + config.prepSeconds;
            RespawnLivingPlayers();
        }

        private void StartActionPhase()
        {
            CurrentState.Value = RoundState.Action;
            phaseEndTime = Time.time + config.actionSeconds;
        }

        private void StartPostRound(TeamSide winner)
        {
            if (winner == TeamSide.Attackers) AttackRoundWins.Value++;
            else DefendRoundWins.Value++;

            CurrentState.Value = RoundState.PostRound;
            phaseEndTime = Time.time + config.postRoundSeconds;
        }

        private void AdvanceByTimer()
        {
            switch (CurrentState.Value)
            {
                case RoundState.Prep:
                    StartActionPhase();
                    break;
                case RoundState.Action:
                    StartPostRound(objectiveDevice != null && objectiveDevice.IsPlanted.Value ? TeamSide.Attackers : TeamSide.Defenders);
                    break;
                case RoundState.PostRound:
                    StartPrepPhase();
                    break;
            }
        }


        public void ReportRoundWinner(TeamSide winner)
        {
            if (!IsServer || CurrentState.Value != RoundState.Action) return;
            StartPostRound(winner);
        }

        public void ReportTeamEliminated(TeamSide eliminated)
        {
            if (!IsServer || CurrentState.Value != RoundState.Action) return;
            StartPostRound(eliminated == TeamSide.Attackers ? TeamSide.Defenders : TeamSide.Attackers);
        }

        [ServerRpc(RequireOwnership = false)]
        public void ReportRoundWinnerServerRpc(TeamSide winner) => ReportRoundWinner(winner);

        [ServerRpc(RequireOwnership = false)]
        public void ReportTeamEliminatedServerRpc(TeamSide eliminated) => ReportTeamEliminated(eliminated);

        private void RespawnLivingPlayers()
        {
            var players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            var atkIndex = 0;
            var defIndex = 0;

            foreach (var player in players)
            {
                if (!player.IsSpawned) continue;
                var spawn = player.Team.Value == TeamSide.Attackers
                    ? attackerSpawns[Mathf.Min(atkIndex++, attackerSpawns.Count - 1)]
                    : defenderSpawns[Mathf.Min(defIndex++, defenderSpawns.Count - 1)];
                player.RespawnAt(spawn.position, spawn.rotation);
            }
        }
    }
}
