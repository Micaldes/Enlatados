using System;
using System.Numerics;
using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Objects.Components;

public class PlayerMovementComponent : Component, IMovementComponent
{
    public Vector2 position { get; set; }
    public PlayerMovementComponent(Vector2 position, GameObject owner): base(owner) { 
        
        this.position = position;

    }
    
    public void  Move(float deltaTime)
    { 
        position = Owner.InputComponent.mousePos; 
    }

}
