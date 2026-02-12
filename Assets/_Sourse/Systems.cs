using Leopotam.EcsLite;
using UnityEngine;

public class CounterSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        var filter = world.Filter<CounterComponent>().End();
        var pool = world.GetPool<CounterComponent>();

        foreach (var entity in filter)
        {
            ref var counter = ref pool.Get(entity);
            counter.Value++;
        }
    }
}

public class MovementSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        var filter = world.Filter<MovementComponent>().End();
        var pool = world.GetPool<MovementComponent>();

        foreach (var entity in filter)
        {
            ref var move = ref pool.Get(entity);

            if (move.Transform == null) continue;

            Vector3 pos = move.Transform.position;
            pos.z += move.ForwardSpeed * Time.deltaTime;
            pos.x = move.StartX + Mathf.Sin(Time.time * move.Frequency) * move.Amplitude;

            move.Transform.position = pos;
        }
    }
}