using UnityEngine;

public class PlayerSetup : MonoBehaviour
{
    [Header("Prefab gracza")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private float playerScale = 1f;

    [Header("Bron")]
    [Tooltip("Przeciagnij tutaj prefab assault3 z folderu Assets/Low Poly Guns/Models/Guns/assault3")]
    [SerializeField] private GameObject weaponPrefab;

    [Header("Animacja")]
    [Tooltip("Przeciagnij tutaj CloneAnimator (Animator Controller)")]
    [SerializeField] private RuntimeAnimatorController animatorController;

    [Header("Strefa spawnu (ta sama co zombie)")]
    [SerializeField] private BoxCollider spawnZone;
    [SerializeField] private float groundY = 0.04f;
    [SerializeField] private float edgeMargin = 1f;
    [SerializeField] private float overlapRadius = 0.8f;

    [Header("Kamera")]
    [SerializeField] private ThirdPersonCamera cameraController;

    private const int MaxAttempts = 100;

    void Start()
    {
        if (playerPrefab == null) { Debug.LogError("[PlayerSetup] Brak prefabu gracza!"); return; }
        if (spawnZone == null)    { Debug.LogError("[PlayerSetup] Przeciagnij SpawnZone!"); return; }

        Vector3 spawnPos = FindFreeSpawnPosition();

        GameObject player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        player.transform.localScale = Vector3.one * playerScale;
        player.name = "Player";
        player.AddComponent<PlayerMovement>();

        if (animatorController != null)
        {
            Animator anim = player.GetComponentInChildren<Animator>();
            if (anim == null)
                anim = player.AddComponent<Animator>();
            anim.runtimeAnimatorController = animatorController;
            anim.applyRootMotion = false;
        }

        if (weaponPrefab != null)
        {
            var wc = player.AddComponent<WeaponController>();
            wc.Setup(weaponPrefab);
            player.AddComponent<SimpleShooting>();
        }
        else
        {
            Debug.LogWarning("[PlayerSetup] Brak prefabu broni! Przeciagnij assault3.fbx do pola Weapon Prefab.");
        }

        if (cameraController != null)
            cameraController.SetTarget(player.transform);
        else
            Debug.LogWarning("[PlayerSetup] Nie przypisano ThirdPersonCamera!");
    }

    Vector3 FindFreeSpawnPosition()
    {
        Bounds b = spawnZone.bounds;
        float minX = b.min.x + edgeMargin;
        float maxX = b.max.x - edgeMargin;
        float minZ = b.min.z + edgeMargin;
        float maxZ = b.max.z - edgeMargin;

        for (int i = 0; i < MaxAttempts; i++)
        {
            Vector3 candidate = new Vector3(
                Random.Range(minX, maxX),
                groundY,
                Random.Range(minZ, maxZ)
            );

            if (!Physics.CheckSphere(candidate + Vector3.up * 1f, overlapRadius, ~0, QueryTriggerInteraction.Ignore))
                return candidate;
        }

        Debug.LogWarning("[PlayerSetup] Brak wolnego miejsca, spawning na srodku strefy.");
        return new Vector3((minX + maxX) * 0.5f, groundY, (b.min.z + b.max.z) * 0.5f);
    }
}
