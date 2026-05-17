using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleShooting : MonoBehaviour
{
    [SerializeField] private float range      = 200f;
    [SerializeField] private int   damage    = 20;
    [SerializeField] private float fireRate  = 0.15f;

    private Transform        _muzzlePoint;
    private float            _nextFireTime;
    private WeaponController _weaponController;

    void Start()
    {
        _weaponController = GetComponent<WeaponController>();
    }

    void Update()
    {
        // Bron moze byc stworzona pozniej niz Start() – szukaj az znajdzie
        if (_muzzlePoint == null)
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "MuzzlePoint") { _muzzlePoint = t; break; }
            }
            return;
        }

        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.isPressed && Time.time >= _nextFireTime)
        {
            Shoot();
            _nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Vector3 origin    = _muzzlePoint.position;
        Vector3 direction = _muzzlePoint.forward;

        Debug.DrawRay(origin, direction * range, Color.red, 2f);

        Vector3 targetPoint = origin + direction * range;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, range))
        {
            targetPoint = hit.point;
            Debug.Log($"[SimpleShooting] Trafiono: {hit.collider.name} ({hit.distance:F1}m)");

            ZombieHealth zombie = hit.collider.GetComponentInParent<ZombieHealth>();
            if (zombie != null)
            {
                zombie.TakeDamage(damage);
                BloodSplatter.SpawnAt(hit.point, hit.normal);
            }
        }

        // Uruchom efekty wizualne (smuga + rozblysk) z WeaponController
        _weaponController?.PlayFireEffects(origin, targetPoint);
    }
}
