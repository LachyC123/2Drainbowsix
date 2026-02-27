using UnityEngine;

namespace Breachline.Weapons
{
    public enum WeaponClass { Rifle, Smg }

    [CreateAssetMenu(menuName = "Breachline/Weapon Definition")]
    public class WeaponDefinitionSO : ScriptableObject
    {
        public string weaponName = "VX-9";
        public WeaponClass weaponClass = WeaponClass.Rifle;
        public int magazineSize = 30;
        public float roundsPerMinute = 700f;
        public float damage = 34f;
        public float spreadHip = 1.1f;
        public float spreadAds = 0.35f;
        public float range = 120f;
        public float adsFov = 52f;
        public RecoilProfileSO recoilProfile;
        public AudioClip fireClip;
    }
}
