using Breachline.Intel;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Gadgets
{
    public class PulseJammerGadget : GadgetBase
    {
        [SerializeField] private float radius = 8f;
        [SerializeField] private float duration = 8f;

        public override void TryUse()
        {
            if (!IsOwner || !CanUse) return;
            TriggerCooldown();
            ActivateJammerServerRpc(transform.position, radius, duration);
        }

        [ServerRpc]
        private void ActivateJammerServerRpc(Vector3 center, float jamRadius, float jamDuration)
        {
            var drones = FindObjectsByType<ScoutDronePawn>(FindObjectsSortMode.None);
            foreach (var drone in drones)
            {
                if (Vector3.Distance(drone.transform.position, center) <= jamRadius)
                {
                    drone.SetJammedClientRpc(jamDuration);
                }
            }
        }
    }
}
