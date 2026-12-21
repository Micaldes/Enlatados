using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enlatados.Scenes.Core.Code.Prototype
{
    public  interface IPrototype 
    {
        public IPrototype clone(); //Método de clonación deep copy
    }
}
