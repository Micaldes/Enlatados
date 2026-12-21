using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enlatados.Scenes.Core.Code.Interfaces
{
    public interface IPooleableObject
    {
        public bool isActive(); //Comprobar si está o no activo


        public void setActive(); //Activar


        public void setInactive(); //Metodo reset
    }
}
