using Breachline.Destruction;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Gadgets
{
    public class BreachChargeGadget : GadgetBase
    {
        [SerializeField] private float breachRadius = 2.2f;
        [SerializeField] private float breachDamage = 250f;

        public override void TryUse()
        {
            if (!IsOwner || !CanUse) return;
            TriggerCooldown();
            DeployChargeServerRpc(transform.position + transform.forward * 1.2f);
        }

        [ServerRpc]
        private void DeployChargeServerRpc(Vector3 position)
        {
            var hits = Physics.OverlapSphere(position, breachRadius);
            foreach (var h in hits)
            {
                var breakable = h.GetComponentInParent<BreakableSurface>();
                if (breakable != null)
                {
                    breakable.ApplyImpactServerRpc(breachDamage, position);
                }
            }
        }
    }
}
