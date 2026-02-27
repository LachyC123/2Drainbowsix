using Breachline.Core;
using UnityEngine;

namespace Breachline.Intel
{
    public class DefenderCameraNode : MonoBehaviour
    {
        [SerializeField] private Camera nodeCamera;

        public bool CanUse(TeamSide side) => side == TeamSide.Defenders;

        public Camera GetCamera() => nodeCamera;
    }
}
