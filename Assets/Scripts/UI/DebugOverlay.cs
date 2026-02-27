using Breachline.Core;
using TMPro;
using Unity.Netcode;
using UnityEngine;

namespace Breachline.UI
{
    public class DebugOverlay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI debugText;

        private void Update()
        {
            if (debugText == null || SceneServiceRegistry.Current == null) return;

            var nm = NetworkManager.Singleton;
            var rm = SceneServiceRegistry.Current.RoundManager;
            var count = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None).Length;

            debugText.text =
                $"Net: {(nm != null && nm.IsListening ? (nm.IsServer ? "Host" : "Client") : "Offline")}\n" +
                $"Clients: {nm?.ConnectedClientsList.Count ?? 0}\n" +
                $"Round: {rm.CurrentState.Value} ({rm.PhaseTimeRemaining.Value:0.0}s)\n" +
                $"Entities: {count}";
        }
    }
}
