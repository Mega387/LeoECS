using UnityEngine;

public struct CounterComponent
{
    public int Value;
}

public struct MovementComponent
{
    public Transform Transform;
    public float ForwardSpeed;
    public float Amplitude;
    public float Frequency;
    public float StartX;
}