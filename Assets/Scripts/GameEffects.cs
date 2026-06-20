using UnityEngine;

/// <summary>
/// Creates lightweight visual effects for gameplay events.
/// </summary>
public static class GameEffects
{
    public static void SpawnShieldBurst(Vector3 position)
    {
        GameObject effectObject = new GameObject("Shield Burst");
        effectObject.transform.position = position;

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.25f;
        main.startLifetime = 0.35f;
        main.startSpeed = 2.8f;
        main.startSize = 0.14f;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.25f, 0.95f, 1f, 1f),
            new Color(0.9f, 1f, 1f, 1f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.loop = false;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 28) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.55f;

        particles.Play();
        Object.Destroy(effectObject, 1f);
    }

    public static void SpawnShieldDisappear(Vector3 position)
    {
        GameObject effectObject = new GameObject("Shield Disappear");
        effectObject.transform.position = position;

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.4f;
        main.startLifetime = 0.55f;
        main.startSpeed = 1.8f;
        main.startSize = 0.11f;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.2f, 0.95f, 1f, 0.95f),
            new Color(1f, 1f, 1f, 0.75f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.loop = false;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 44) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 1.35f;
        shape.radiusThickness = 0.18f;

        particles.Play();
        Object.Destroy(effectObject, 1.25f);
    }

    public static void SpawnOverheatPuff(Vector3 position)
    {
        GameObject effectObject = new GameObject("Overheat Puff");
        effectObject.transform.position = position;

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.18f;
        main.startLifetime = 0.28f;
        main.startSpeed = 1.1f;
        main.startSize = 0.13f;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.62f, 0.12f, 0.95f),
            new Color(1f, 0.12f, 0.02f, 0.75f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.loop = false;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 16) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.18f;

        particles.Play();
        Object.Destroy(effectObject, 0.75f);
    }

    public static void SpawnGameOverBurst(Vector3 position)
    {
        GameObject effectObject = new GameObject("GameOver Burst");
        effectObject.transform.position = position;

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.45f;
        main.startLifetime = 0.55f;
        main.startSpeed = 4.5f;
        main.startSize = 0.22f;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.2f, 0.9f, 1f, 1f),
            new Color(1f, 0.35f, 0.12f, 1f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.loop = false;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 36) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.15f;

        particles.Play();
        Object.Destroy(effectObject, 1.5f);
    }
}
