using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Objects.Components;
using Raylib_cs;
using System;
using System.Numerics;

public class LataMovementComponent : Component, IMovementComponent
{
    public Vector2 position { get; set; }
    public float angularSpeed { get; private set; } // Grados/segundo
    public float rotation { get; set; }             // Ángulo actual en grados (0 - 360)

    private readonly float _speed;
    private readonly float _mitadAncho; // Para que no se salga por los lados

    // Rebote al recibir un disparo
    private const float FUERZA_LATERAL = 250f;
    private const float FUERZA_VERTICAL = 450f;
    private const float FRENADO = 4f;   // Más alto = el rebote dura menos
    private Vector2 _impulso;           // Velocidad extra del golpe, se va apagando

    public LataMovementComponent(Vector2 position, float speed, float mitadAncho, GameObject owner) : base(owner)
    {
        this.position = position;
        _speed = speed;
        _mitadAncho = mitadAncho;
        Reset();
    }

    public void Reset()
    {
        _impulso = Vector2.Zero;

        // Ángulo inicial aleatorio
        rotation = Random.Shared.NextSingle() * 360f;

        // Dirección aleatoria + velocidad angular variada (p. ej. 45°/s a 240°/s)
        float dirRot = Random.Shared.Next(2) == 0 ? -1f : 1f;
        float magRot = Random.Shared.NextSingle() * 195f + 45f;
        angularSpeed = dirRot * magRot;
    }

    public void ApplyHitImpulse(Vector2 puntoImpacto)
    {
        // Empuje: hacia arriba y hacia el lado contrario al disparo
        float lado = Math.Clamp((position.X - puntoImpacto.X) / _mitadAncho, -1f, 1f);
        _impulso = new Vector2(lado * FUERZA_LATERAL, -FUERZA_VERTICAL);

        // Invierte sentido y da un extra de giro dentro de un rango controlado
        float dir = MathF.Abs(angularSpeed) > 0.01f
            ? -MathF.Sign(angularSpeed)
            : (Random.Shared.Next(2) == 0 ? -1f : 1f);

        float nuevaMag = MathF.Min(MathF.Max(MathF.Abs(angularSpeed) * 1.25f, 120f), 280f);
        angularSpeed = dir * nuevaMag;
    }

    public void Move(float deltaTime)
    {
        // Caída normal + impulso del golpe
        float x = position.X + _impulso.X * deltaTime;
        float y = position.Y + (_speed + _impulso.Y) * deltaTime;

        // Si toca un lateral, rebota hacia dentro
        float maxX = Raylib.GetScreenWidth() - _mitadAncho;
        if (x < _mitadAncho || x > maxX)
        {
            x = Math.Clamp(x, _mitadAncho, maxX);
            _impulso.X = -_impulso.X;
        }

        position = new Vector2(x, y);
        _impulso *= MathF.Exp(-FRENADO * deltaTime);

        rotation += angularSpeed * deltaTime;
        rotation %= 360f;
        if (rotation < 0f) rotation += 360f;
    }
}