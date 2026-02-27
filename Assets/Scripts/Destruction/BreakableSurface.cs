using Unity.Netcode;
using UnityEngine;

namespace Breachline.Destruction
{
    public class BreakableSurface : NetworkBehaviour
    {
        public enum SurfaceType { Door, WeakWall, Glass }

        [SerializeField] private SurfaceType surfaceType;
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private GameObject intactVisual;
        [SerializeField] private GameObject damagedVisual;
        [SerializeField] private GameObject destroyedVisual;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip breachClip;

        public NetworkVariable<float> Health = new(100f);

        public override void OnNetworkSpawn()
        {
            if (IsServer) Health.Value = maxHealth;
            Health.OnValueChanged += (_, value) => UpdateVisual(value);
            UpdateVisual(Health.Value);
        }

        [ServerRpc(RequireOwnership = false)]
        public void ApplyImpactServerRpc(float damage, Vector3 point)
        {
            if (Health.Value <= 0f) return;
            Health.Value = Mathf.Max(0f, Health.Value - damage);
            if (Health.Value <= 0f && audioSource != null && breachClip != null)
            {
                audioSource.PlayOneShot(breachClip);
            }
        }

        private void UpdateVisual(float health)
        {
            float normalized = health / maxHealth;
            if (intactVisual != null) intactVisual.SetActive(normalized > 0.6f);
            if (damagedVisual != null) damagedVisual.SetActive(normalized <= 0.6f && normalized > 0f);
            if (destroyedVisual != null) destroyedVisual.SetActive(normalized <= 0f);

            if (normalized <= 0f)
            {
                var col = GetComponent<Collider>();
                if (col != null) col.enabled = false;
            }
        }
    }
}
