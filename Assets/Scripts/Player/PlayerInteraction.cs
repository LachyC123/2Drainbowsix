using Breachline.Core;
using Breachline.Intel;
using UnityEngine;

namespace Breachline.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float interactDistance = 3f;

        private void Update()
        {
            var controller = GetComponent<PlayerController>();
            if (controller == null || !controller.IsOwner) return;

            if (Input.GetKeyDown(KeyCode.F))
            {
                TryInteractObjective(controller.OwnerClientId);
            }

            if (Input.GetMouseButtonDown(2))
            {
                SceneServiceRegistry.Current.TeamCameraManager.BroadcastPingClientRpc(playerCamera.transform.position + playerCamera.transform.forward * 8f, controller.Team.Value);
            }
        }

        private void TryInteractObjective(ulong playerId)
        {
            if (!Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out var hit, interactDistance)) return;
            var objective = hit.collider.GetComponentInParent<ObjectiveDevice>();
            if (objective != null)
            {
                objective.BeginInteractServerRpc(playerId);
            }
        }
    }
}
