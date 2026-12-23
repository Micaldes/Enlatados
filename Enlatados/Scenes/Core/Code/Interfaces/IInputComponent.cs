using System;
using System.Numerics;
using Enlatados.Scenes.Core.Code.Interfaces;
public interface IInputComponent
{
    public Vector2 mousePos { get; set; }

    public bool mouseLeftPressed {  get; set; }
    public void Input();

    void setCommand(ICommand objetoComando);

}
