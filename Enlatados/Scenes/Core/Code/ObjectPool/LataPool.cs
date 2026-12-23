using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Prototype;
using Raylib_cs;
using System.Collections.Generic;

namespace Enlatados.Scenes.Core.Code.ObjectPool
{
    public class LataPool : IPool<Lata>
    {
        public List<Lata> coleccion { get; set; }
        SoundLoader soundSystem = ServiceLocator.getInstance().GetService<SoundLoader>();



        public LataPool(int tamaño, List<IPrototype> prototipos)
        {
            coleccion = new List<Lata>();

            for (int i = 0; i < tamaño; i++)
            {
                int idx = Random.Shared.Next(prototipos.Count);
                Lata clon = (Lata)prototipos[idx].clone();
                clon.AddObserver(soundSystem);
                coleccion.Add(clon);
            }
        }

        //Versión antigua del constructor. Para latas normales
        //public LataPool(int tamaño, Texture2D texture, float speed)
        //{
        //    coleccion = new List<Lata>();

        //    for (int i = 0; i < tamaño; i++)
        //    {
        //        coleccion.Add(new Lata(texture, speed));
        //        coleccion[i].AddObserver(soundSystem);
        //    }
        //}

        private int _siguiente = 0; //Desde donde se busca la proxima lata libre

        public Lata getNextAvailable()
        {
            for (int n = 0; n < coleccion.Count; n++)
            {
                int i = (_siguiente + n) % coleccion.Count; //Recorre toda la lista, pero empezando por donde lo dejo

                if (!coleccion[i].isActive())
                {
                    _siguiente = (i + 1) % coleccion.Count;
                    coleccion[i].setActive(); // Primero la activas
                    return coleccion[i];      // Luego la devuelves
                }
            }

            return null; // Solo devuelve null si recorrió TODA la lista y no había ninguna libre
        }

        public void returnObject(Lata dato)
        {
            if (dato != null)
            {
                dato.setInactive();
            }
        }
    }
}