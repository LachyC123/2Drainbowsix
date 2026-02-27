using UnityEngine;

namespace Breachline.Weapons
{
    [CreateAssetMenu(menuName = "Breachline/Recoil Profile")]
    public class RecoilProfileSO : ScriptableObject
    {
        public AnimationCurve horizontal = AnimationCurve.Linear(0, 0.1f, 1, 0.2f);
        public AnimationCurve vertical = AnimationCurve.Linear(0, 0.3f, 1, 0.45f);
        public float returnSpeed = 7f;
    }
}
