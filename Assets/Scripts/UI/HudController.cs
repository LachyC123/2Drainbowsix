using Breachline.Core;
using Breachline.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Breachline.UI
{
    public class HudController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI ammoText;
        [SerializeField] private TextMeshProUGUI roundStateText;
        [SerializeField] private TextMeshProUGUI compassText;
        [SerializeField] private Slider objectiveProgress;

        private PlayerCombat localCombat;
        private ObjectiveDevice objective;

        private void Start()
        {
            localCombat = FindFirstObjectByType<PlayerCombat>();
            objective = FindFirstObjectByType<ObjectiveDevice>();
        }

        private void Update()
        {
            if (localCombat != null)
            {
                ammoText.text = $"AMMO {localCombat.Ammo}";
                compassText.text = $"HDG {(int)localCombat.transform.eulerAngles.y:000}";
            }

            if (SceneServiceRegistry.Current != null)
            {
                var round = SceneServiceRegistry.Current.RoundManager;
                roundStateText.text = $"{round.CurrentState.Value} - {round.PhaseTimeRemaining.Value:0}";
            }

            if (objective != null)
            {
                objectiveProgress.gameObject.SetActive(objective.Progress.Value > 0f);
                objectiveProgress.value = objective.Progress.Value;
            }
        }
    }
}
