using Unity.Netcode;
using UnityEngine;

namespace Breachline.Gadgets
{
    public class ScoutDroneGadget : GadgetBase
    {
        [SerializeField] private NetworkObject dronePrefab;

        public override void TryUse()
        {
            if (!IsOwner || !CanUse || dronePrefab == null) return;
            TriggerCooldown();
            SpawnDroneServerRpc(transform.position + transform.forward + Vector3.up * 0.2f);
        }

        [ServerRpc]
        private void SpawnDroneServerRpc(Vector3 pos)
        {
            var drone = Instantiate(dronePrefab, pos, Quaternion.identity);
            drone.SpawnWithOwnership(OwnerClientId);
        }
    }
}
