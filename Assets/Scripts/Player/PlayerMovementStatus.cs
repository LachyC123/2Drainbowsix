using Unity.Netcode;
using UnityEngine;

namespace Breachline.Player
{
    public class PlayerMovementStatus : NetworkBehaviour
    {
        public NetworkVariable<float> SlowMultiplier = new(1f);
        private float recoverAt;

        private void Update()
        {
            if (!IsServer) return;
            if (Time.time >= recoverAt && SlowMultiplier.Value < 1f)
            {
                SlowMultiplier.Value = 1f;
            }
        }

        [ServerRpc(RequireOwnership = false)]
        public void ApplySlowServerRpc(float seconds)
        {
            SlowMultiplier.Value = 0.6f;
            recoverAt = Time.time + seconds;
        }
    }
}
