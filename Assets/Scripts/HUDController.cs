using TMPro;
using UnityEngine;

namespace BattleRoyale.Foundation
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private HealthSystem trackedHealth;
        [SerializeField] private WeaponSystem trackedWeapon;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text shieldText;
        [SerializeField] private TMP_Text ammoText;
        [SerializeField] private TMP_Text hotbarText;

        private void OnEnable()
        {
            if (trackedHealth != null)
            {
                trackedHealth.OnVitalsChanged += UpdateVitals;
            }

            if (trackedWeapon != null)
            {
                trackedWeapon.OnAmmoChanged += UpdateAmmo;
            }
        }

        private void Start()
        {
            if (trackedHealth != null)
            {
                UpdateVitals(trackedHealth.CurrentHealth, trackedHealth.CurrentShield);
            }

            if (trackedWeapon != null && trackedWeapon.EquippedWeapon != null)
            {
                UpdateAmmo(trackedWeapon.CurrentAmmo, trackedWeapon.EquippedWeapon.ammoCapacity);
                hotbarText.text = trackedWeapon.EquippedWeapon.weaponName;
            }
        }

        private void OnDisable()
        {
            if (trackedHealth != null)
            {
                trackedHealth.OnVitalsChanged -= UpdateVitals;
            }

            if (trackedWeapon != null)
            {
                trackedWeapon.OnAmmoChanged -= UpdateAmmo;
            }
        }

        private void UpdateVitals(float health, float shield)
        {
            if (healthText != null) healthText.text = $"HP {health:0}";
            if (shieldText != null) shieldText.text = $"SH {shield:0}";
        }

        private void UpdateAmmo(int current, int max)
        {
            if (ammoText != null) ammoText.text = $"AMMO {current}/{max}";
        }
    }
}
