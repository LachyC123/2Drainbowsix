using Breachline.Core;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Player
{
    public class PlayerHealth : NetworkBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        public NetworkVariable<float> Health = new(100f);
        public NetworkVariable<bool> IsDead = new(false);

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                Health.Value = maxHealth;
                IsDead.Value = false;
            }
        }

        [ServerRpc(RequireOwnership = false)]
        public void ApplyDamageServerRpc(float amount, ulong attackerId)
        {
            if (IsDead.Value) return;
            Health.Value = Mathf.Max(0f, Health.Value - amount);
            if (Health.Value > 0f) return;

            IsDead.Value = true;
            HandleDeath();
        }

        private void HandleDeath()
        {
            var controller = GetComponent<PlayerController>();
            if (controller == null) return;

            var team = controller.Team.Value;
            bool anyAlive = false;
            foreach (var player in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            {
                if (player.Team.Value != team) continue;
                var hp = player.GetComponent<PlayerHealth>();
                if (hp != null && !hp.IsDead.Value)
                {
                    anyAlive = true;
                    break;
                }
            }

            if (!anyAlive)
            {
                SceneServiceRegistry.Current.RoundManager.ReportTeamEliminated(team);
            }
        }

        public void ResetHealth()
        {
            if (!IsServer) return;
            Health.Value = maxHealth;
            IsDead.Value = false;
        }
    }
}
