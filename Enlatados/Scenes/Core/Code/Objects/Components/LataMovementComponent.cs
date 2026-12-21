using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Objects.Components;
using System;
using System.Numerics;

public class LataMovementComponent : Component, IMovementComponent
{
    public Vector2 position { get; set; }
    public float angularSpeed { get; private set; } // Grados/segundo
    public float rotation { get; set; }             // Ángulo actual en grados (0 - 360)

    private readonly float _speed;

    public LataMovementComponent(Vector2 position, float speed, GameObject owner) : base(owner)
    {
        this.position = position;
        _speed = speed;
        Reset();
    }

    public void Reset()
    {
        // Ángulo inicial aleatorio
        rotation = Random.Shared.NextSingle() * 360f;

        // Dirección aleatoria + velocidad angular variada (p. ej. 45°/s a 240°/s)
        float dirRot = Random.Shared.Next(2) == 0 ? -1f : 1f;
        float magRot = Random.Shared.NextSingle() * 195f + 45f;
        angularSpeed = dirRot * magRot;
    }

    public void ApplyHitImpulse()
    {
        // Invierte sentido y da un extra de giro dentro de un rango controlado
        float dir = MathF.Abs(angularSpeed) > 0.01f
            ? -MathF.Sign(angularSpeed)
            : (Random.Shared.Next(2) == 0 ? -1f : 1f);

        float nuevaMag = MathF.Min(MathF.Max(MathF.Abs(angularSpeed) * 1.25f, 120f), 280f);
        angularSpeed = dir * nuevaMag;
    }

    public void Move(float deltaTime)
    {
        position = new Vector2(position.X, position.Y + _speed * deltaTime);

        rotation += angularSpeed * deltaTime;
        rotation %= 360f;
        if (rotation < 0f) rotation += 360f;
    }
}