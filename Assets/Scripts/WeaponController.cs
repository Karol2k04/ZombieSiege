using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WeaponController : MonoBehaviour
{
    private GameObject _weaponPrefab;
    private float      _shootRange = 200f;
    private float      _shootRate  = 0.15f;
    private float      _nextShootTime;
    private Camera     _camera;

    private LineRenderer _tracerCore;  // waska jasna srodkowa smuga
    private LineRenderer _tracerGlow;  // szerokie poswiate ognia
    private Light        _muzzleLight;
    private Transform    _weaponTransform;
    private Transform    _muzzlePoint;

    [SerializeField] private Vector3 muzzleLocalOffset = new Vector3(0f, 0f, -0.3f);

    private const int   GunDamage      = 20;
    private const float TracerDuration = 0.09f;

    public void Setup(GameObject weaponPrefab, float shootRange = 200f)
    {
        _weaponPrefab = weaponPrefab;
        _shootRange   = shootRange;
    }

    void Start()
    {
        _camera = Camera.main;
        AttachWeaponToHand();
    }

    void AttachWeaponToHand()
    {
        if (_weaponPrefab == null)
        {
            Debug.LogWarning("[WeaponController] Brak weaponPrefab!");
            return;
        }

        Transform rightHand = FindBone("Right wrist");
        if (rightHand == null)
        {
            Debug.LogWarning("[WeaponController] Nie znaleziono kosci 'Right wrist'.");
            return;
        }

        GameObject weapon = Instantiate(_weaponPrefab, rightHand);
        weapon.transform.localPosition = Vector3.zero;
        weapon.transform.localRotation = Quaternion.Euler(0f, 180f, -90f);
        weapon.transform.localScale    = new Vector3(0.08333336f, 0.08333336f, 0.1166667f);
        _weaponTransform = weapon.transform;

        // Punkt lufy
        _muzzlePoint = weapon.transform.Find("MuzzlePoint");
        if (_muzzlePoint == null)
        {
            GameObject muzzleGo = new GameObject("MuzzlePoint");
            muzzleGo.transform.SetParent(weapon.transform);
            muzzleGo.transform.localPosition = muzzleLocalOffset;
            muzzleGo.transform.localRotation = Quaternion.identity;
            _muzzlePoint = muzzleGo.transform;
        }

        // Materialy smug – addytywny shader daje efekt blasku/ognia
        Shader glowShader = Shader.Find("Legacy Shaders/Particles/Additive")
                         ?? Shader.Find("Particles/Additive")
                         ?? Shader.Find("Sprites/Default");

        // --- Zewnetrzna smuga (szerokie poswiate ognia) ---
        GameObject glowObj = new GameObject("TracerGlow");
        glowObj.transform.SetParent(weapon.transform);
        _tracerGlow               = glowObj.AddComponent<LineRenderer>();
        _tracerGlow.positionCount = 2;
        _tracerGlow.useWorldSpace = true;
        _tracerGlow.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _tracerGlow.receiveShadows    = false;

        Material glowMat = new Material(glowShader);
        _tracerGlow.material = glowMat;

        _tracerGlow.widthCurve = new AnimationCurve(
            new Keyframe(0f, 1f), new Keyframe(0.15f, 0.6f), new Keyframe(1f, 0.05f)
        );
        _tracerGlow.widthMultiplier = 0.12f;

        Gradient glowGrad = new Gradient();
        glowGrad.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(1f, 0.9f, 0.3f), 0f),
                new GradientColorKey(new Color(1f, 0.35f, 0f),  0.25f),
                new GradientColorKey(new Color(0.7f, 0f, 0f),   0.7f),
                new GradientColorKey(new Color(0.2f, 0f, 0f),   1f),
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f,   0f),
                new GradientAlphaKey(0.85f, 0.3f),
                new GradientAlphaKey(0.3f, 0.75f),
                new GradientAlphaKey(0f,   1f),
            }
        );
        _tracerGlow.colorGradient = glowGrad;
        _tracerGlow.enabled       = false;

        // --- Wewnetrzna smuga (waska bialo-zolta rdzen) ---
        GameObject coreObj = new GameObject("TracerCore");
        coreObj.transform.SetParent(weapon.transform);
        _tracerCore               = coreObj.AddComponent<LineRenderer>();
        _tracerCore.positionCount = 2;
        _tracerCore.useWorldSpace = true;
        _tracerCore.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _tracerCore.receiveShadows    = false;

        Material coreMat = new Material(glowShader);
        _tracerCore.material = coreMat;

        _tracerCore.widthCurve = new AnimationCurve(
            new Keyframe(0f, 1f), new Keyframe(0.1f, 0.5f), new Keyframe(1f, 0.02f)
        );
        _tracerCore.widthMultiplier = 0.03f;

        Gradient coreGrad = new Gradient();
        coreGrad.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(1f,  1f,  1f),  0f),
                new GradientColorKey(new Color(1f,  1f,  0.6f), 0.1f),
                new GradientColorKey(new Color(1f,  0.8f, 0.1f), 0.5f),
                new GradientColorKey(new Color(1f,  0.3f, 0f),  1f),
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.4f),
                new GradientAlphaKey(0f, 1f),
            }
        );
        _tracerCore.colorGradient = coreGrad;
        _tracerCore.enabled       = false;

        // Blask z lufy
        GameObject lightObj               = new GameObject("MuzzleLight");
        lightObj.transform.SetParent(weapon.transform);
        lightObj.transform.localPosition  = Vector3.zero;
        _muzzleLight           = lightObj.AddComponent<Light>();
        _muzzleLight.type      = LightType.Point;
        _muzzleLight.color     = new Color(1f, 0.7f, 0.2f);
        _muzzleLight.range     = 5f;
        _muzzleLight.intensity = 10f;
        _muzzleLight.enabled   = false;

        Debug.Log("[WeaponController] Bron podpieta do: " + rightHand.name);
    }

    Transform FindBone(string boneName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>())
            if (t.name.Contains(boneName)) return t;
        return null;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // Strzal obsluguje SimpleShooting
        // if (Mouse.current.leftButton.isPressed && Time.time >= _nextShootTime)
        // {
        //     Shoot();
        //     _nextShootTime = Time.time + _shootRate;
        // }
    }

    void Shoot()
    {
        if (_camera == null) return;

        // Ray przez srodek ekranu – niezaleznie od orientacji kamery zawsze idzie "przez celownik"
        Ray ray = _camera.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f));

        Vector3 targetPoint = ray.origin + ray.direction * _shootRange;

        if (Physics.Raycast(ray, out RaycastHit hit, _shootRange))
        {
            targetPoint = hit.point;

            ZombieHealth zombie = hit.collider.GetComponentInParent<ZombieHealth>();
            if (zombie != null)
            {
                zombie.TakeDamage(GunDamage);
                BloodSplatter.SpawnAt(hit.point, hit.normal);
            }

            Debug.Log($"[Shoot] Trafiono: {hit.collider.gameObject.name}");
        }

        Vector3 muzzlePos = _muzzlePoint != null ? _muzzlePoint.position
                          : (_weaponTransform != null ? _weaponTransform.position : ray.origin);

        // Smuga zawsze od lufy DO punktu na ktory wskazuje celownik
        StartCoroutine(ShowEffects(muzzlePos, targetPoint));
    }

    public void PlayFireEffects(Vector3 from, Vector3 to)
    {
        StartCoroutine(ShowEffects(from, to));
    }

    IEnumerator ShowEffects(Vector3 start, Vector3 end)
    {
        SetTracer(start, end, true);
        if (_muzzleLight != null) _muzzleLight.enabled = true;

        // Szybkie zanikanie smugi
        float elapsed = 0f;
        while (elapsed < TracerDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / TracerDuration;

            // Zwez smuge przy zanikaniu
            if (_tracerGlow != null) _tracerGlow.widthMultiplier  = Mathf.Lerp(0.12f,  0f, t);
            if (_tracerCore != null) _tracerCore.widthMultiplier  = Mathf.Lerp(0.03f,  0f, t);
            if (_muzzleLight != null) _muzzleLight.intensity      = Mathf.Lerp(10f,    0f, t);

            yield return null;
        }

        SetTracer(start, end, false);
        if (_muzzleLight != null)
        {
            _muzzleLight.intensity = 10f;
            _muzzleLight.enabled   = false;
        }
        if (_tracerGlow != null) _tracerGlow.widthMultiplier = 0.12f;
        if (_tracerCore != null) _tracerCore.widthMultiplier = 0.03f;
    }

    void SetTracer(Vector3 start, Vector3 end, bool visible)
    {
        if (_tracerGlow != null)
        {
            _tracerGlow.enabled = visible;
            if (visible) { _tracerGlow.SetPosition(0, start); _tracerGlow.SetPosition(1, end); }
        }
        if (_tracerCore != null)
        {
            _tracerCore.enabled = visible;
            if (visible) { _tracerCore.SetPosition(0, start); _tracerCore.SetPosition(1, end); }
        }
    }
}
