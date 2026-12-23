using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Interfaces;
namespace Enlatados.Scenes.Core.Code.Command
    
{
    public class ShootCommand : ICommand
    {
        //Este es un objeto comando concreto

        private Player _player; //Referencia a player

        public ShootCommand(Player p)
        {
                this._player = p;
            this._player.InputComponent.setCommand(this);
        }

        public void execute()
        {
            _player.Disparar(); //Receiver del patrón
        }
    }
}
