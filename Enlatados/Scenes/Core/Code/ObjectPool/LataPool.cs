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



        public LataPool(int tamaño, List<IPrototype> prototipos, int[] pesos)
        {
            coleccion = new List<Lata>();
            //para no alterar la lista de prototipos de latas a clonar, hacemos:
            int[] indices = GenerarIndices(pesos); //array de índices de prototipos de latas. Los índices están repetidos por peso. Por ejemplo, si el prototipo 3 tiene peso=2 y los demás peso=1, el array será [1,2,3,3,4,5]

            for (int i = 0; i < tamaño; i++)
            {
                int idx = indices[Random.Shared.Next(indices.Length)]; //Selecciona un índice random de la lista de índices
                Lata clon = (Lata)prototipos[idx].clone(); //clona el prototipo con dicho índice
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

        private int[] GenerarIndices(int[] pesos) //genera un nuevo array con contenido los índices del prototipo duplicados tantas veces como su peso
        {
            List<int> indices = new List<int>();

            for (int i = 0; i < pesos.Length; i++)
            {
                for (int j = 0; j < pesos[i]; j++)
                {
                    indices.Add(i);
                }
            }

            return indices.ToArray();
        }
    }
}