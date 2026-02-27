using Breachline.Data;
using Breachline.Intel;
using Breachline.Pooling;
using UnityEngine;

namespace Breachline.Core
{
    public class SceneServiceRegistry : MonoBehaviour
    {
        [field: SerializeField] public GameModeConfigSO GameModeConfig { get; private set; }
        [field: SerializeField] public RoundManager RoundManager { get; private set; }
        [field: SerializeField] public TeamCameraManager TeamCameraManager { get; private set; }
        [field: SerializeField] public PoolService PoolService { get; private set; }

        public static SceneServiceRegistry Current { get; private set; }

        private void Awake()
        {
            Current = this;
        }
    }
}
