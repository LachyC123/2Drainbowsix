using System.Collections.Generic;
using Breachline.Core;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.Intel
{
    public class TeamCameraManager : NetworkBehaviour
    {
        [SerializeField] private List<DefenderCameraNode> defenderCams = new();

        [ClientRpc]
        public void BroadcastPingClientRpc(Vector3 worldPoint, TeamSide forTeam)
        {
            Debug.Log($"Ping for {forTeam}: {worldPoint}");
        }

        public DefenderCameraNode GetCameraAt(int index)
        {
            if (defenderCams.Count == 0) return null;
            return defenderCams[Mathf.Abs(index) % defenderCams.Count];
        }
    }
}
