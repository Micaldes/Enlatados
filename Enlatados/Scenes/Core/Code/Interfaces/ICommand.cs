using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enlatados.Scenes.Core.Code.Interfaces
{
    public interface ICommand
    {

        public void execute(); //Operación de deshacer no será necesario.
    }
}
