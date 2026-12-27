using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using Enlatados.Scenes;
namespace Enlatados.Scenes.Core.Code.HUD;
    public class Puntaje : IHud, IObserver<EventId>
    {

        //Puntaje
        private int puntos = 0;

    // Cartel de arriba a la derecha
    private static readonly Rectangle _cartelPuntos = new Rectangle(Raylib.GetScreenWidth() - 320 - 20, 20, 320, 76);
    private const int PIXEL = 4;

        // Aviso flotante de puntaje que se suma al acertar
        //private static readonly Color ColorPuntos = new Color(120, 255, 140, 255);
        private const float DURACION_PUNTOS = 1.2f;
        private float _puntosRestante = 0f;



        public void OnUpdate(EventId data)
        {
            if (data == EventId.Impacts) {
            puntos++;
            }
        }

        public void Render()
        {
            CartelMadera.DibujarPanel(_cartelPuntos, 1);
            CartelMadera.DibujarTexto("PUNTOS", (int)_cartelPuntos.X + 54, (int)_cartelPuntos.Y + 30, 20, CartelMadera.ColorTexto);
            CartelMadera.DibujarTexto(puntos.ToString(), (int)_cartelPuntos.X + 150, (int)_cartelPuntos.Y + 28, 40, CartelMadera.ColorNeon);
        }

        public void Update(float deltaFijo)
        {
            if (_puntosRestante > 0f)
            {
                _puntosRestante -= deltaFijo;
            }
        }

        public int GetPuntos()
        {
            return puntos;
        }
}
