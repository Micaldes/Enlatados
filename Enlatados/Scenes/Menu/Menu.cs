using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using static ImageAssets.ImageID;

namespace Enlatados.Scenes.Menu
{
    public class Menu : IScenesState
    {
        public States StateID { get; } = States.State_Menu;
        public StateManager StateManagement { get; set; } = StateManager.getInstance();
        ServiceLocator controladorServicios = ServiceLocator.getInstance();
        private int SCREEN_WIDTH = Raylib.GetScreenWidth();
        private int SCREEN_HEIGHT = Raylib.GetScreenHeight();

        private StaticObject _bg;

        // AREAS BOTONES (Ajusta los números según tu resolución)
        private static float escala = Raylib.GetScreenHeight() / 1080f;

        private Rectangle Jugar = new Rectangle(
            860 * escala, 340 * escala, 200 * escala, 50 * escala);

        private Rectangle Ajustes = new Rectangle(
            860 * escala, 410 * escala, 200 * escala, 50 * escala);

        private Rectangle Creditos = new Rectangle(
            860 * escala, 480 * escala, 200 * escala, 50 * escala);

        // ESTETICA BOTONES (cambia aquí los colores)
        private static readonly Color ColorMadera = new Color(150, 84, 44, 255);
        private static readonly Color ColorMaderaClara = new Color(196, 122, 68, 255);  // Canto de arriba
        private static readonly Color ColorMaderaOscura = new Color(108, 58, 32, 255);  // Canto de abajo
        private static readonly Color ColorBorde = new Color(48, 26, 18, 255);
        private static readonly Color ColorTexto = new Color(255, 236, 200, 255);
        private static readonly Color ColorNeon = new Color(255, 214, 92, 255);         // Con el raton encima
                                                                                        // Madera oscurecida con el raton encima
        private static readonly Color HoverMadera = new Color(92, 48, 26, 255);
        private static readonly Color HoverMaderaClara = new Color(128, 70, 38, 255);
        private static readonly Color HoverMaderaOscura = new Color(66, 33, 18, 255);
        private static readonly Color ColorSombra = new Color(20, 10, 6, 120);
        private const int PIXEL = 4;       // Tamaño de cada "pixel", parecido al del fondo
        private const int TAM_TEXTO = 30;  // Multiplo de 10 para que la letra se vea nitida
    

        private Vector2 _mousePos;


        public Menu()
        {
            _bg = new StaticObject(new Vector2(0, 0), controladorServicios.GetService<ImageLoader>().GetTexture(MenuEnlatados), SCREEN_WIDTH, SCREEN_HEIGHT);
        }

        public void Enter()
        {

            // Arranca la música si estaba parada, o la deja seguir si vienes de otra pantalla de menú
            controladorServicios.GetService<SoundLoader>().PlayMusic(SoundAssets.SoundID.MenuMusic);
        }

        public void HandleInput()
        {
            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                var mousePos = Raylib.GetMousePosition();

                if (Raylib.CheckCollisionPointRec(mousePos, Jugar))
                {
                    StateManagement.changeState(States.State_Core);
                }
                else if (Raylib.CheckCollisionPointRec(mousePos, Ajustes))
                {
                    StateManagement.changeState(States.State_Settings);
                }
                else if (Raylib.CheckCollisionPointRec(mousePos, Creditos))
                {
                    StateManagement.changeState(States.State_Credits);
                }
            }
        }


        public void Update()
        {
            //Aqui hacer que los botones se oscurezcan al pasar el raton por encima del boton pero sin pulsar
            _mousePos = Raylib.GetMousePosition(); // DibujarBoton la usa para saber si el raton esta encima
        }

        //Mostrar cambios por pantalla
        public void Render()
        {
            // ((Dibujar Fondo))
            _bg.Render();

            CartelMadera.DibujarBoton(Jugar, "JUGAR", _mousePos);
            CartelMadera.DibujarBoton(Ajustes, "AJUSTES", _mousePos);
            CartelMadera.DibujarBoton(Creditos, "CREDITOS", _mousePos);
        }

        //Dibuja un boton con sombra, borde, reflejo y texto centrado
        //Dibuja un boton como un cartel de madera pixelado, con texto centrado
        private void DibujarBoton(Rectangle area, string texto)
        {
            bool encima = Raylib.CheckCollisionPointRec(_mousePos, area);
            int x = (int)area.X, y = (int)area.Y, w = (int)area.Width, h = (int)area.Height;

            // Sombra y borde
            DibujarBloque(x + PIXEL, y + PIXEL, w, h, ColorSombra);
            DibujarBloque(x, y, w, h, encima ? ColorNeon : ColorBorde);

            // Tabla de madera, con el canto claro arriba y el oscuro abajo
            int ix = x + PIXEL, iy = y + PIXEL, iw = w - PIXEL * 2, ih = h - PIXEL * 2;
            Raylib.DrawRectangle(ix, iy, iw, ih, encima ? HoverMadera : ColorMadera);
            Raylib.DrawRectangle(ix, iy, iw, PIXEL, encima ? HoverMaderaClara : ColorMaderaClara);
            Raylib.DrawRectangle(ix, iy + ih - PIXEL, iw, PIXEL, encima ? HoverMaderaOscura : ColorMaderaOscura);

            // Clavos a los lados
            Color colorTexto = encima ? ColorNeon : ColorTexto;
            int clavoY = y + (h - PIXEL) / 2;
            Raylib.DrawRectangle(ix + PIXEL, clavoY, PIXEL, PIXEL, colorTexto);
            Raylib.DrawRectangle(ix + iw - PIXEL * 2, clavoY, PIXEL, PIXEL, colorTexto);

            // Texto centrado, con una sombra para que se lea mejor
            int textoX = x + (w - Raylib.MeasureText(texto, TAM_TEXTO)) / 2;
            int textoY = y + (h - TAM_TEXTO) / 2;
            Raylib.DrawText(texto, textoX + 3, textoY + 3, TAM_TEXTO, ColorBorde);
            Raylib.DrawText(texto, textoX, textoY, TAM_TEXTO, colorTexto);
        }

        //Rectangulo con las esquinas recortadas un "pixel"
        private void DibujarBloque(int x, int y, int w, int h, Color color)
        {
            Raylib.DrawRectangle(x + PIXEL, y, w - PIXEL * 2, PIXEL, color);
            Raylib.DrawRectangle(x, y + PIXEL, w, h - PIXEL * 2, color);
            Raylib.DrawRectangle(x + PIXEL, y + h - PIXEL, w - PIXEL * 2, PIXEL, color);
        }

        public void Exit()
        {
            //Limpieza
            _bg.Unload();
        }
    }
}