using Breachline.Player;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Core
{
    public class ObjectiveDevice : NetworkBehaviour
    {
        [SerializeField] private float plantDuration = 4.5f;
        [SerializeField] private float defuseDuration = 5f;

        public NetworkVariable<bool> IsPlanted = new(false);
        public NetworkVariable<float> Progress = new(0f);

        private ulong interactorId;
        private bool hasInteractor;
        private bool isDefusing;

        private void Update()
        {
            if (!IsServer || !hasInteractor) return;

            Progress.Value += Time.deltaTime / (isDefusing ? defuseDuration : plantDuration);
            if (Progress.Value < 1f) return;

            if (!isDefusing)
            {
                IsPlanted.Value = true;
                Progress.Value = 0f;
                hasInteractor = false;
            }
            else
            {
                IsPlanted.Value = false;
                Progress.Value = 0f;
                hasInteractor = false;
                SceneServiceRegistry.Current.RoundManager.ReportRoundWinner(TeamSide.Defenders);
            }
        }

        [ServerRpc(RequireOwnership = false)]
        public void BeginInteractServerRpc(ulong playerId)
        {
            var player = FindPlayer(playerId);
            if (player == null) return;

            var canPlant = player.Team.Value == TeamSide.Attackers && !IsPlanted.Value;
            var canDefuse = player.Team.Value == TeamSide.Defenders && IsPlanted.Value;
            if (!canPlant && !canDefuse) return;

            isDefusing = canDefuse;
            interactorId = playerId;
            hasInteractor = true;
            Progress.Value = 0f;
        }

        [ServerRpc(RequireOwnership = false)]
        public void CancelInteractServerRpc(ulong playerId)
        {
            if (!hasInteractor || interactorId != playerId) return;
            hasInteractor = false;
            Progress.Value = 0f;
        }

        private PlayerController FindPlayer(ulong playerId)
        {
            foreach (var p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            {
                if (p.OwnerClientId == playerId) return p;
            }
            return null;
        }
    }
}
