using UnityEngine;

namespace BattleRoyale.Foundation
{
    [CreateAssetMenu(fileName = "Weapon", menuName = "BattleRoyale/Weapon")]
    public class WeaponSO : ScriptableObject
    {
        public string weaponName;
        public float damage = 25f;
        public float fireRate = 10f;
        public AnimationCurve recoilCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        public int ammoCapacity = 30;
        public float headshotMultiplier = 2f;
    }
}
