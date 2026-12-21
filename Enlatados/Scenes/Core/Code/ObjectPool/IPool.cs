using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enlatados.Scenes.Core.Code.ObjectPool
{
    public interface IPool<T>
    {
        public List<T>coleccion { get; set; }

        public T getNextAvailable(); //Metodo get

        public void returnObject(T dato); //Metodo release
    }
}
