using UnityEngine;

namespace BattleRoyale.Foundation
{
    public class HealthSystem : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float maxShield = 50f;

        public float CurrentHealth { get; private set; }
        public float CurrentShield { get; private set; }

        public event System.Action<float, float> OnVitalsChanged;
        public event System.Action OnDied;

        private void Awake()
        {
            CurrentHealth = maxHealth;
            CurrentShield = maxShield;
            OnVitalsChanged?.Invoke(CurrentHealth, CurrentShield);
        }

        public void ApplyDamage(float amount)
        {
            float shieldDamage = Mathf.Min(CurrentShield, amount);
            CurrentShield -= shieldDamage;
            float healthDamage = amount - shieldDamage;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - healthDamage);
            OnVitalsChanged?.Invoke(CurrentHealth, CurrentShield);

            if (CurrentHealth <= 0f)
            {
                OnDied?.Invoke();
            }
        }

        public void Restore(float healthAmount, float shieldAmount)
        {
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + healthAmount);
            CurrentShield = Mathf.Min(maxShield, CurrentShield + shieldAmount);
            OnVitalsChanged?.Invoke(CurrentHealth, CurrentShield);
        }
    }
}
