using System.Numerics;
using Raylib_cs;
using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Objects.Components;
public class RenderComponent : Component, IRenderComponent
{
    public Texture2D texture { get; set; }
    public float Scale { get; set; }
    public RenderComponent(Texture2D texture, GameObject owner, float scale = 1.0f) : base(owner)
    {

        this.texture = texture;
        this.Scale = scale;
    }

    public void Render()
    {
        float rotacion = 0f;
        if (Owner.MovementComponent is LataMovementComponent mov)
        {
            rotacion = mov.rotation;
        }

        float ancho = texture.Width * Scale;
        float alto = texture.Height * Scale;

        Rectangle source = new Rectangle(0f, 0f, texture.Width, texture.Height);
        Rectangle dest = new Rectangle(
            Owner.MovementComponent.position.X,
            Owner.MovementComponent.position.Y,
            ancho,
            alto
        );
        Vector2 origin = new Vector2(ancho * 0.5f, alto * 0.5f);

        Raylib.DrawTexturePro(
             texture,
             source,
             dest,
             origin,
             rotacion, // Rotación en grados
             Color.White
         );

        // Si la lata acaba de recibir un impacto, se dibuja otra vez en blanco por encima
        if (Owner is Lata lata && lata.EstaDestellando())
        {
            Raylib.BeginBlendMode(BlendMode.Additive); // Suma luz, así la lata se aclara en vez de taparse
            Raylib.DrawTexturePro(
                texture,
                source,
                dest,
                origin,
                rotacion,
                Raylib.Fade(Color.White, 0.75f)
            );
            Raylib.EndBlendMode();
        }
    }
}