using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using Enlatados.Scenes;
namespace Enlatados.Scenes.Core.Code.HUD
{
    public class Cronometro : IHud, IObserver<EventId>
    {
        private float time = 30;
        private float tiempoMaximo = 30;  //Para saber cuanto hay que llenar la barra

        //Aviso de poco tiempo
        private const float TIEMPO_CRITICO = 10;
        private static readonly Color ColorAviso = new Color(255, 90, 70, 255);

        //Cartel de arriba a la izquierda
        private static readonly Rectangle _cartel = new Rectangle(20, 20, 320, 76);
        private const int PIXEL = 4;

        //Aviso flotante de "+5" al destruir una lata
        private static readonly Color ColorBonus = new Color(120, 255, 140, 255);
        private const float DURACION_BONUS = 1.2f;
        private float _bonusRestante = 0f;

        //Mensajes de animo al destruir una lata
        private static readonly string[] MENSAJES =
        {
            "NICE!", "GREAT SHOT!", "BULLSEYE!", "BOOM!",
            "ON FIRE!", "ONE MORE!", "SMASHED IT!", "DIRECT HIT!"
        };
        private const float DURACION_MENSAJE = 1.1f;
        private float _mensajeRestante = 0f;
        private string _mensaje = "";
        private int _ultimoMensaje = -1;//Para no repetir el mismo dos veces seguidas
        private Vector2 _posMensaje;//Donde estaba la lata al reventarla

        private float _parpadeo = 0f;//Avanza con el tiempo para hacer parpadear los segundos

        public void Update(float deltaFijo)
        {
            time -= deltaFijo;
            _parpadeo += deltaFijo;

            if (_bonusRestante > 0f)
            {
                _bonusRestante -= deltaFijo;
            }

            if (_mensajeRestante > 0f)
            {
                _mensajeRestante -= deltaFijo;
            }
        }

        public void Render() //Aqui lo casteamos a entero para que se vea bien
        {
            int segundos = Math.Max(0, (int)Math.Ceiling(time));

            // Con poco tiempo los numeros se ponen rojos y parpadean
            bool critico = time <= TIEMPO_CRITICO;
            Color color = critico ? ColorAviso : CartelMadera.ColorNeon;
            if (critico && Math.Sin(_parpadeo * 8) < -0.3)
            {
                color = CartelMadera.ColorTexto;
            }

            CartelMadera.DibujarPanel(_cartel, 1);
            CartelMadera.DibujarTexto("TIEMPO", (int)_cartel.X + 54, (int)_cartel.Y + 30, 20, CartelMadera.ColorTexto);
            CartelMadera.DibujarTexto(segundos.ToString(), (int)_cartel.X + 150, (int)_cartel.Y + 28, 40, color);

            DibujarBarra(color);

            // "+5" al lado del cartel, mientras dura el aviso
            if (_bonusRestante > 0f)
            {
                int subida = (int)((1 - _bonusRestante / DURACION_BONUS) * 20); // Sube mientras se desvanece
                CartelMadera.DibujarTexto("+5", (int)(_cartel.X + _cartel.Width + 30), (int)_cartel.Y + 30 - subida, 30, ColorBonus);
            }

            DibujarMensaje();
        }

        //Barra de bloques que se va vaciando segun baja el tiempo
        private void DibujarBarra(Color color)
        {
            int x = (int)_cartel.X + PIXEL * 3;
            int y = (int)(_cartel.Y + _cartel.Height) - PIXEL * 5 - 6;
            int ancho = (int)_cartel.Width - PIXEL * 6;
            int alto = PIXEL * 3;

            Raylib.DrawRectangle(x, y, ancho, alto, new Color(66, 33, 18, 255));

            float parte = Math.Clamp(time / tiempoMaximo, 0f, 1f);
            int bloques = ancho / (PIXEL * 2);
            for (int i = 0; i < bloques; i++)
            {
                if ((i + 0.5f) / bloques <= parte)
                {
                    Raylib.DrawRectangle(x + i * PIXEL * 2, y, PIXEL * 2 - 2, alto, color);
                }
            }
        }

        //Mensaje de animo junto a la lata destruida, que crece, sube y se desvanece
        private void DibujarMensaje()
        {
            if (_mensajeRestante <= 0f)
            {
                return;
            }

            float avance = 1 - _mensajeRestante / DURACION_MENSAJE; // De 0 a 1
            int tam = 40 + (int)(avance * 20);                      // Crece un poco
            int alpha = (int)(255 * Math.Min(1, (1 - avance) * 2)); // Se desvanece al final

            // Centrado sobre la lata, sin salirse de la pantalla
            int mitad = Raylib.MeasureText(_mensaje, tam) / 2;
            int x = (int)Math.Clamp(_posMensaje.X, mitad + 10, Raylib.GetScreenWidth() - mitad - 10);
            int y = (int)Math.Max(10, _posMensaje.Y - 40 - avance * 30);

            Color color = new Color(255, 214, 92, alpha);
            Color sombra = new Color(48, 26, 18, alpha);
            Raylib.DrawText(_mensaje, x - mitad + 4, y + 4, tam, sombra);
            Raylib.DrawText(_mensaje, x - mitad, y, tam, color);
        }

        //Elige un mensaje al azar, distinto del anterior
        private void NuevoMensaje()
        {
            int indice;
            do
            {
                indice = Random.Shared.Next(MENSAJES.Length);
            }
            while (indice == _ultimoMensaje && MENSAJES.Length > 1);

            _ultimoMensaje = indice;
            _mensaje = MENSAJES[indice];
            _mensajeRestante = DURACION_MENSAJE;
            _posMensaje = Raylib.GetMousePosition(); // La lata muere de un clic, asi que ahi estaba
        }

        public bool getFinished() {
            return time <= 0;
        }
        public void OnUpdate(EventId data)
        {
            if (data == EventId.BonusTimeDestroyed)
            {
                time += 5;
                _bonusRestante = DURACION_BONUS; // Dispara el aviso de "+5"
                NuevoMensaje();

                if (time > tiempoMaximo)
                {
                    tiempoMaximo = time; // Asi la barra nunca se sale del cartel
                }
            }
        }

    }
}