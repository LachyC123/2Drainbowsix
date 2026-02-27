using Unity.Netcode;
using UnityEngine;

namespace Breachline.Intel
{
    [RequireComponent(typeof(CharacterController))]
    public class ScoutDronePawn : NetworkBehaviour
    {
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float jumpForce = 5f;

        private CharacterController cc;
        private Vector3 velocity;
        private float jammedUntil;

        private void Awake() => cc = GetComponent<CharacterController>();

        private void Update()
        {
            if (!IsOwner) return;
            if (Time.time < jammedUntil) return;

            var input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            cc.Move(transform.TransformDirection(input.normalized) * (moveSpeed * Time.deltaTime));

            if (cc.isGrounded && Input.GetKeyDown(KeyCode.Space))
            {
                velocity.y = jumpForce;
            }
            velocity.y += Physics.gravity.y * Time.deltaTime;
            cc.Move(velocity * Time.deltaTime);

            if (Input.GetMouseButtonDown(2))
            {
                DronePingServerRpc(transform.position + transform.forward * 6f);
            }
        }

        [ServerRpc]
        private void DronePingServerRpc(Vector3 worldPoint)
        {
            Breachline.Core.SceneServiceRegistry.Current.TeamCameraManager.BroadcastPingClientRpc(worldPoint, Core.TeamSide.Attackers);
        }

        [ClientRpc]
        public void SetJammedClientRpc(float duration)
        {
            if (!IsOwner) return;
            jammedUntil = Time.time + duration;
        }
    }
}
