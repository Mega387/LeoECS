using Leopotam.EcsLite;
using UnityEngine;

public class EcsStartup : MonoBehaviour
{
    public GameObject ballPrefab;
    public float speed = 5f;
    public float amplitude = 2f;
    public float frequency = 3f;
    public int ballCount = 1000;

    EcsWorld _world;
    IEcsSystems _systems;

    void Start()
    {
        _world = new EcsWorld();
        _systems = new EcsSystems(_world);
        int cntEntity = _world.NewEntity();
        var counterPool = _world.GetPool<CounterComponent>();
        counterPool.Add(cntEntity);

        var movePool = _world.GetPool<MovementComponent>();
        for (int i = 0; i < ballCount; i++)
        {
            int entity = _world.NewEntity();
            Vector3 startPos = new Vector3(Random.Range(-10f, 10f), 0.5f, Random.Range(-5f, 5f));
            GameObject go = Instantiate(ballPrefab, startPos, Quaternion.identity);

            ref var move = ref movePool.Add(entity);
            move.Transform = go.transform;
            move.ForwardSpeed = speed;
            move.Amplitude = amplitude;
            move.Frequency = frequency;
            move.StartX = startPos.x;
        }

        _systems
            .Add(new CounterSystem())
            .Add(new MovementSystem())
            .Init();
    }

    void Update()
    {
        _systems?.Run();
    }

    void OnDestroy()
    {
        _systems?.Destroy();
        _world?.Destroy();
    }
}