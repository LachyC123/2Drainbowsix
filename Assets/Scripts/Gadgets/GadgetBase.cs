using Unity.Netcode;
using UnityEngine;

namespace Breachline.Gadgets
{
    public abstract class GadgetBase : NetworkBehaviour
    {
        [SerializeField] protected string gadgetName = "Gadget";
        [SerializeField] protected float cooldownSeconds = 15f;
        protected float cooldownRemaining;

        public string GadgetName => gadgetName;
        public bool CanUse => cooldownRemaining <= 0f;

        protected virtual void Update()
        {
            if (!IsOwner) return;
            cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
        }

        public abstract void TryUse();

        protected void TriggerCooldown() => cooldownRemaining = cooldownSeconds;
    }
}
