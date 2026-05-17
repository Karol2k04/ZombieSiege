using UnityEngine;
using System.Collections.Generic;

public class CharacterSpawner : MonoBehaviour
{
    [Header("Ustawienia")]
    [SerializeField] private GameObject characterPrefab;
    [SerializeField] private BoxCollider spawnZone;
    [SerializeField] private int spawnCount = 10;

    [Header("Skala postaci")]
    [Tooltip("Jezeli postac jest za duza, zmien na 0.01")]
    [SerializeField] private float characterScale = 1f;

    [Header("Podloga")]
    [Tooltip("Position Y plaszczyzny/podlogi ze sceny")]
    [SerializeField] private float groundY = 0.04f;

    [Header("Kolizje")]
    [Tooltip("Promien strefy wolnej wokol postaci przy spawnie")]
    [SerializeField] private float overlapRadius = 0.5f;
    [Tooltip("Margines od krawedzi SpawnZone - zapobiega spawnowi przy murach")]
    [SerializeField] private float edgeMargin = 1.5f;

    private const int MaxAttemptsPerCharacter = 100;
    private readonly List<Vector3> _spawnedPositions = new List<Vector3>();

    void Start()
    {
        if (characterPrefab == null)
        {
            Debug.LogError("[CharacterSpawner] Brak prefabu postaci!");
            return;
        }
        if (spawnZone == null)
        {
            Debug.LogError("[CharacterSpawner] Brak SpawnZone!");
            return;
        }

        _spawnedPositions.Clear();
        SpawnCharacters();
    }

    void SpawnCharacters()
    {
        Bounds bounds = spawnZone.bounds;

        // zmniejsz obszar spawnu o margines od krawedzi
        float minX = bounds.min.x + edgeMargin;
        float maxX = bounds.max.x - edgeMargin;
        float minZ = bounds.min.z + edgeMargin;
        float maxZ = bounds.max.z - edgeMargin;

        if (minX >= maxX || minZ >= maxZ)
        {
            Debug.LogError("[CharacterSpawner] SpawnZone jest za maly po uwzglednieniu marginesu! Zmniejsz Edge Margin lub powieksz SpawnZone.");
            return;
        }

        int spawned = 0;

        for (int i = 0; i < spawnCount; i++)
        {
            bool placed = false;

            for (int attempt = 0; attempt < MaxAttemptsPerCharacter; attempt++)
            {
                Vector3 spawnPos = new Vector3(
                    Random.Range(minX, maxX),
                    groundY,
                    Random.Range(minZ, maxZ)
                );

                // sprawdz czy miejsce wolne na wysokosci postaci
                Vector3 overlapCenter = spawnPos + Vector3.up * 1.0f;
                if (Physics.CheckSphere(overlapCenter, overlapRadius, ~0, QueryTriggerInteraction.Ignore))
                    continue;

                Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                GameObject character = Instantiate(characterPrefab, spawnPos, rotation);
                character.transform.localScale = Vector3.one * characterScale;
                character.name = $"Prisoner_{i + 1}";
                _spawnedPositions.Add(spawnPos);
                spawned++;
                placed = true;
                break;
            }

            if (!placed)
                Debug.LogWarning($"[CharacterSpawner] Nie udalo sie postawic postaci nr {i + 1}. Sprobuj zmniejszyc Overlap Radius lub Edge Margin.");
        }

        Debug.Log($"[CharacterSpawner] Postawiono {spawned}/{spawnCount} postaci.");
    }

    void OnDrawGizmosSelected()
    {
        if (spawnZone == null) return;

        // strefa spawnu (zielona)
        Bounds b = spawnZone.bounds;
        Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
        Gizmos.DrawCube(b.center, b.size);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(b.center, b.size);

        // strefa po marginesie (zolta)
        Vector3 innerSize = new Vector3(b.size.x - edgeMargin * 2f, b.size.y, b.size.z - edgeMargin * 2f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(b.center, innerSize);

        // punkty gdzie stanely postacie (niebieskie)
        Gizmos.color = Color.cyan;
        foreach (var pos in _spawnedPositions)
            Gizmos.DrawSphere(pos, 0.3f);
    }
}
