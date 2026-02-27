using UnityEngine;

namespace Breachline.Data
{
    [CreateAssetMenu(menuName = "Breachline/Game Mode Config")]
    public class GameModeConfigSO : ScriptableObject
    {
        public int teamSize = 5;
        public float prepSeconds = 35f;
        public float actionSeconds = 165f;
        public float postRoundSeconds = 8f;
        public float plantSeconds = 4.5f;
        public float defuseSeconds = 5f;
        public int roundsToWin = 4;
    }
}
