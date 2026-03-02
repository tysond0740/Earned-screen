using UnityEngine;

namespace BattleRoyale.Foundation
{
    public interface IHitscanService
    {
        bool Fire(Ray ray, float maxDistance, out RaycastHit hit);
    }

    public sealed class LocalAuthoritativeHitscanService : IHitscanService
    {
        private readonly LayerMask layerMask;

        public LocalAuthoritativeHitscanService(LayerMask layerMask)
        {
            this.layerMask = layerMask;
        }

        public bool Fire(Ray ray, float maxDistance, out RaycastHit hit)
        {
            return Physics.Raycast(ray, out hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore);
        }
    }

    public class WeaponSystem : MonoBehaviour
    {
        [SerializeField] private Camera firingCamera;
        [SerializeField] private WeaponSO equippedWeapon;
        [SerializeField] private float maxDistance = 300f;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private float spread = 0.008f;

        private IHitscanService hitscanService;
        private float nextFireTime;
        private int currentAmmo;

        public int CurrentAmmo => currentAmmo;
        public WeaponSO EquippedWeapon => equippedWeapon;
        public event System.Action<int, int> OnAmmoChanged;

        private void Awake()
        {
            hitscanService = new LocalAuthoritativeHitscanService(hitMask);
            Equip(equippedWeapon);
        }

        public void InjectHitscan(IHitscanService service)
        {
            hitscanService = service;
        }

        public void Equip(WeaponSO weapon)
        {
            equippedWeapon = weapon;
            currentAmmo = equippedWeapon != null ? equippedWeapon.ammoCapacity : 0;
            if (equippedWeapon != null)
            {
                OnAmmoChanged?.Invoke(currentAmmo, equippedWeapon.ammoCapacity);
            }
        }

        public bool TryFire(bool isHeadshotHint = false)
        {
            if (equippedWeapon == null || Time.time < nextFireTime || currentAmmo <= 0 || firingCamera == null)
            {
                return false;
            }

            nextFireTime = Time.time + (1f / equippedWeapon.fireRate);
            currentAmmo--;
            OnAmmoChanged?.Invoke(currentAmmo, equippedWeapon.ammoCapacity);

            Vector3 dir = firingCamera.transform.forward + new Vector3(Random.Range(-spread, spread), Random.Range(-spread, spread), 0f);
            Ray ray = new Ray(firingCamera.transform.position, dir.normalized);

            if (hitscanService.Fire(ray, maxDistance, out RaycastHit hit))
            {
                float damage = equippedWeapon.damage;
                bool headshot = isHeadshotHint || hit.collider.CompareTag("Head");
                if (headshot)
                {
                    damage *= equippedWeapon.headshotMultiplier;
                }

                var health = hit.collider.GetComponentInParent<HealthSystem>();
                health?.ApplyDamage(damage);
            }

            float recoilKick = equippedWeapon.recoilCurve.Evaluate(1f - ((float)currentAmmo / equippedWeapon.ammoCapacity));
            firingCamera.transform.localRotation *= Quaternion.Euler(-recoilKick, 0f, 0f);
            return true;
        }
    }
}
