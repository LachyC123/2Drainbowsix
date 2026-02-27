using Breachline.Player;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Gadgets
{
    public class SnareTrap : NetworkBehaviour
    {
        [SerializeField] private float damage = 20f;
        [SerializeField] private float slowSeconds = 2.5f;

        private void OnTriggerEnter(Collider other)
        {
            if (!IsServer) return;
            var target = other.GetComponentInParent<PlayerController>();
            if (target == null || target.Team.Value != Core.TeamSide.Attackers) return;

            var health = target.GetComponent<PlayerHealth>();
            if (health != null) health.ApplyDamageServerRpc(damage, OwnerClientId);
            target.GetComponent<PlayerMovementStatus>()?.ApplySlowServerRpc(slowSeconds);
            ShowWarningClientRpc(target.OwnerClientId);
            GetComponent<NetworkObject>().Despawn();
        }

        [ClientRpc]
        private void ShowWarningClientRpc(ulong playerId)
        {
            if (NetworkManager.Singleton.LocalClientId != playerId) return;
            Debug.Log("Snare triggered! Movement impaired.");
        }
    }
}
