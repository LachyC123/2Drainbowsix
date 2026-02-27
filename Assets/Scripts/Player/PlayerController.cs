using Breachline.Core;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : NetworkBehaviour
    {
        [Header("Speeds")]
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float sprintSpeed = 5.5f;
        [SerializeField] private float crouchSpeed = 2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float leanAngle = 12f;

        [SerializeField] private Camera playerCamera;

        public NetworkVariable<TeamSide> Team = new(TeamSide.Attackers);
        public NetworkVariable<bool> IsCrouched = new(false);
        public NetworkVariable<bool> IsSprinting = new(false);
        public NetworkVariable<float> LeanAmount = new(0f);

        private CharacterController cc;
        private Vector3 velocity;
        private float yaw;
        private float pitch;

        private void Awake() => cc = GetComponent<CharacterController>();

        public override void OnNetworkSpawn()
        {
            if (!IsOwner && playerCamera != null)
            {
                playerCamera.enabled = false;
            }
        }

        private void Update()
        {
            if (!IsOwner) return;
            HandleLook();
            HandleMove();
            HandleStanceAndLean();
        }

        private void HandleLook()
        {
            yaw += Input.GetAxis("Mouse X") * 2f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2f, -80f, 80f);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (playerCamera != null)
            {
                playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, LeanAmount.Value * leanAngle);
            }
        }

        private void HandleMove()
        {
            var x = Input.GetAxisRaw("Horizontal");
            var z = Input.GetAxisRaw("Vertical");
            var dir = (transform.right * x + transform.forward * z).normalized;

            var sprint = Input.GetKey(KeyCode.LeftShift) && z > 0.2f && !IsCrouched.Value;
            var speed = IsCrouched.Value ? crouchSpeed : (sprint ? sprintSpeed : walkSpeed);
            var status = GetComponent<PlayerMovementStatus>();
            if (status != null) speed *= status.SlowMultiplier.Value;
            IsSprinting.Value = sprint;

            cc.Move(dir * (speed * Time.deltaTime));
            if (cc.isGrounded && velocity.y < 0f) velocity.y = -2f;
            velocity.y += gravity * Time.deltaTime;
            cc.Move(velocity * Time.deltaTime);
        }

        private void HandleStanceAndLean()
        {
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                IsCrouched.Value = !IsCrouched.Value;
                cc.height = IsCrouched.Value ? 1.2f : 1.8f;
            }

            float targetLean = 0f;
            if (Input.GetKey(KeyCode.Q)) targetLean = -1f;
            if (Input.GetKey(KeyCode.E)) targetLean = 1f;
            LeanAmount.Value = Mathf.MoveTowards(LeanAmount.Value, targetLean, Time.deltaTime * 8f);
        }

        public void RespawnAt(Vector3 position, Quaternion rotation)
        {
            cc.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            cc.enabled = true;
            GetComponent<PlayerHealth>()?.ResetHealth();
        }
    }
}
