using Breachline.Destruction;
using Breachline.Weapons;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Player
{
    public class PlayerCombat : NetworkBehaviour
    {
        [SerializeField] private WeaponDefinitionSO primaryWeapon;
        [SerializeField] private Transform muzzle;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private AudioSource audioSource;

        private float shotCooldown;
        private int ammo;
        private float recoilT;
        private bool ads;

        public int Ammo => ammo;
        public bool IsAds => ads;

        public override void OnNetworkSpawn()
        {
            ammo = primaryWeapon.magazineSize;
        }

        private void Update()
        {
            if (!IsOwner || GetComponent<PlayerHealth>().IsDead.Value) return;

            ads = Input.GetMouseButton(1);
            if (playerCamera != null)
            {
                var targetFov = ads ? primaryWeapon.adsFov : 72f;
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFov, Time.deltaTime * 14f);
            }

            shotCooldown -= Time.deltaTime;
            if (Input.GetMouseButton(0) && shotCooldown <= 0f && ammo > 0)
            {
                Fire();
            }
        }

        private void Fire()
        {
            shotCooldown = 60f / primaryWeapon.roundsPerMinute;
            ammo--;
            recoilT += 0.12f;
            if (audioSource != null && primaryWeapon.fireClip != null) audioSource.PlayOneShot(primaryWeapon.fireClip);

            var spread = ads ? primaryWeapon.spreadAds : primaryWeapon.spreadHip;
            var shotDir = playerCamera.transform.forward;
            shotDir += playerCamera.transform.right * Random.Range(-spread, spread) * 0.01f;
            shotDir += playerCamera.transform.up * Random.Range(-spread, spread) * 0.01f;

            FireServerRpc(playerCamera.transform.position, shotDir.normalized);
        }

        [ServerRpc]
        private void FireServerRpc(Vector3 origin, Vector3 dir)
        {
            if (Physics.Raycast(origin, dir, out var hit, primaryWeapon.range, ~0, QueryTriggerInteraction.Ignore))
            {
                var hp = hit.collider.GetComponentInParent<PlayerHealth>();
                if (hp != null)
                {
                    hp.ApplyDamageServerRpc(primaryWeapon.damage, OwnerClientId);
                }

                var breakable = hit.collider.GetComponentInParent<BreakableSurface>();
                if (breakable != null)
                {
                    breakable.ApplyImpactServerRpc(30f, hit.point);
                }
            }
        }
    }
}
