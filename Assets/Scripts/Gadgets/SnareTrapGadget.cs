using Unity.Netcode;
using UnityEngine;

namespace Breachline.Gadgets
{
    public class SnareTrapGadget : GadgetBase
    {
        [SerializeField] private NetworkObject trapPrefab;

        public override void TryUse()
        {
            if (!IsOwner || !CanUse || trapPrefab == null) return;
            TriggerCooldown();
            PlaceTrapServerRpc(transform.position + transform.forward * 0.8f);
        }

        [ServerRpc]
        private void PlaceTrapServerRpc(Vector3 pos)
        {
            var trap = Instantiate(trapPrefab, pos, Quaternion.identity);
            trap.SpawnWithOwnership(OwnerClientId);
        }
    }
}
