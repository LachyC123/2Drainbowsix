using Breachline.Player;
using UnityEngine;

namespace Breachline.Audio
{
    [RequireComponent(typeof(AudioSource), typeof(CharacterController))]
    public class FootstepAudioController : MonoBehaviour
    {
        [SerializeField] private AudioClip[] footstepClips;
        [SerializeField] private float walkInterval = 0.5f;
        [SerializeField] private float sprintInterval = 0.32f;
        [SerializeField] private float crouchInterval = 0.8f;

        private CharacterController cc;
        private AudioSource audioSource;
        private PlayerController player;
        private float nextStep;

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
            audioSource = GetComponent<AudioSource>();
            player = GetComponent<PlayerController>();
        }

        private void Update()
        {
            if (player == null || !player.IsOwner || !cc.isGrounded || cc.velocity.magnitude < 0.2f) return;
            if (Time.time < nextStep || footstepClips.Length == 0) return;

            var clip = footstepClips[Random.Range(0, footstepClips.Length)];
            audioSource.volume = player.IsCrouched.Value ? 0.25f : (player.IsSprinting.Value ? 0.95f : 0.6f);
            audioSource.PlayOneShot(clip);

            nextStep = Time.time + (player.IsCrouched.Value ? crouchInterval : (player.IsSprinting.Value ? sprintInterval : walkInterval));
        }
    }
}
