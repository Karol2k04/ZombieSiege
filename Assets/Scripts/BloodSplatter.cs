using UnityEngine;

public static class BloodSplatter
{
    // Wywolaj po trafieniu zombie: BloodSplatter.SpawnAt(hit.point, hit.normal);
    public static void SpawnAt(Vector3 worldPosition, Vector3 hitNormal)
    {
        SpawnParticleBurst(worldPosition, hitNormal);
        SpawnGroundDecals(worldPosition);
    }

    // --- Efekt cząsteczkowy (krew tryska) ---
    static void SpawnParticleBurst(Vector3 pos, Vector3 normal)
    {
        GameObject go = new GameObject("BloodBurst");
        go.transform.position = pos;

        // Kieruj efekt zgodnie z normalna powierzchni (krew tryska "z" zombie)
        Vector3 up = normal != Vector3.zero ? normal : Vector3.up;
        go.transform.rotation = Quaternion.LookRotation(up) * Quaternion.Euler(90f, 0f, 0f);

        ParticleSystem ps = go.AddComponent<ParticleSystem>();

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Sprites/Default"));

        var main = ps.main;
        main.loop        = false;
        main.playOnAwake = false;
        main.gravityModifier = 4f;
        main.startLifetime  = new ParticleSystem.MinMaxCurve(0.3f, 1.1f);
        main.startSpeed     = new ParticleSystem.MinMaxCurve(1f, 5f);
        main.startSize      = new ParticleSystem.MinMaxCurve(0.03f, 0.15f);
        main.startColor     = new ParticleSystem.MinMaxGradient(
            new Color(0.55f, 0f, 0f, 1f),
            new Color(0.85f, 0.05f, 0.05f, 1f)
        );

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 20, 40) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle     = 55f;
        shape.radius    = 0.05f;

        ps.Play();
        Object.Destroy(go, 3f);
    }

    // --- Plamy krwi na ziemi (quad-decale) ---
    static void SpawnGroundDecals(Vector3 pos)
    {
        // Znajdz Y podlogi pod zombie (raycast w dol)
        float groundY = pos.y;
        if (Physics.Raycast(pos + Vector3.up * 0.5f, Vector3.down, out RaycastHit groundHit, 3f))
            groundY = groundHit.point.y;

        int count = Random.Range(4, 7);
        for (int i = 0; i < count; i++)
        {
            Vector2 offset2D = Random.insideUnitCircle * 0.7f;
            Vector3 decalPos = new Vector3(
                pos.x + offset2D.x,
                groundY + 0.005f,   // tuż nad podłogą – brak z-fightingu
                pos.z + offset2D.y
            );

            GameObject decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
            decal.name = "BloodDecal";
            decal.transform.position = decalPos;
            // Quad lezy poziomo
            decal.transform.rotation = Quaternion.Euler(90f, Random.Range(0f, 360f), 0f);

            float size = Random.Range(0.12f, 0.45f);
            decal.transform.localScale = new Vector3(size, size, size);

            // Usun kolider zeby nie przeszkadzal strzelaniu
            Object.Destroy(decal.GetComponent<Collider>());

            // Ciemnoczerwony material
            var mr  = decal.GetComponent<MeshRenderer>();
            var mat = new Material(Shader.Find("Sprites/Default"));
            float r = Random.Range(0.35f, 0.55f);
            mat.color = new Color(r, 0f, 0f, 0.92f);
            mr.material = mat;

            // Plamy znikają po 60 sekundach
            Object.Destroy(decal, 60f);
        }
    }
}
