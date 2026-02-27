using Breachline.Intel;
using Breachline.Player;
using UnityEngine;

namespace Breachline.Spectator
{
    public class SpectatorController : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        private int camIndex;

        private void Update()
        {
            var health = GetComponent<PlayerHealth>();
            if (health == null || !health.IsOwner || !health.IsDead.Value) return;

            camIndex += (int)Input.mouseScrollDelta.y;
            if (Input.GetMouseButtonDown(2))
            {
                var camManager = Breachline.Core.SceneServiceRegistry.Current.TeamCameraManager;
                var cam = camManager.GetCameraAt(camIndex);
                if (cam != null && playerCamera != null)
                {
                    playerCamera.transform.SetPositionAndRotation(cam.GetCamera().transform.position, cam.GetCamera().transform.rotation);
                }
            }
        }
    }
}
