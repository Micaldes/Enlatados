using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using static ImageAssets.ImageID;

namespace Enlatados.Scenes.Settings
{
    public class Settings : IScenesState
    {

        public States StateID { get; } = States.State_Settings; //Identificador del estado actual

        public StateManager StateManagement { get; set; } = StateManager.getInstance();
        ServiceLocator controladorServicios = ServiceLocator.getInstance();
        private int SCREEN_WIDTH = Raylib.GetScreenWidth();
        private int SCREEN_HEIGHT = Raylib.GetScreenHeight();

        private StaticObject _bg;

        // Volumen general, de 0 a 10. Es static para que se conserve al salir y volver a entrar
        private const int VOLUMEN_MAX = 10;
        private static int _volumen = VOLUMEN_MAX;

        // AREAS del cartel y de los botones
        private Rectangle _panel;
        private Rectangle BajarVolumen;
        private Rectangle SubirVolumen;
        private Rectangle Volver;

        // Barra de volumen
        private const int TAM_BLOQUE = 30;
        private const int HUECO = 10;
        private static readonly Color ColorBloqueVacio = new Color(66, 33, 18, 255);

        private Vector2 _mousePos;

        public Settings()
        {
            _bg = new StaticObject(new Vector2(0, 0), controladorServicios.GetService<ImageLoader>().GetTexture(MenuEnlatados), SCREEN_WIDTH, SCREEN_HEIGHT);

            _panel = new Rectangle((SCREEN_WIDTH - 700) / 2, SCREEN_HEIGHT * 0.28f, 700, SCREEN_HEIGHT * 0.4f);
            Volver = new Rectangle((SCREEN_WIDTH - 200) / 2, SCREEN_HEIGHT * 0.80f, 200, 50);

            // Los botones - y + van a los lados de la barra, en la tercera tabla
            float botonY = CentroFila(2) - 25;
            BajarVolumen = new Rectangle(SCREEN_WIDTH / 2 - 270, botonY, 50, 50);
            SubirVolumen = new Rectangle(SCREEN_WIDTH / 2 + 220, botonY, 50, 50);
        }

        public void HandleInput()
        {
            if (Raylib.IsKeyPressed(KeyboardKey.Escape))
            {
                StateManagement.changeState(States.State_Menu);
            }
            else if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                var mousePos = Raylib.GetMousePosition();

                if (Raylib.CheckCollisionPointRec(mousePos, BajarVolumen))
                {
                    CambiarVolumen(-1);
                }
                else if (Raylib.CheckCollisionPointRec(mousePos, SubirVolumen))
                {
                    CambiarVolumen(1);
                }
                else if (Raylib.CheckCollisionPointRec(mousePos, Volver))
                {
                    StateManagement.changeState(States.State_Menu);
                }
            }
        }

        //Logica Continua de ese estado
        public void Update()
        {
            _mousePos = Raylib.GetMousePosition();
        }

        public void Render()
        {
            _bg.Render();

            // Cartel con tres tablas: titulo, volumen y barra
            int centroX = SCREEN_WIDTH / 2;
            CartelMadera.DibujarPanel(_panel, 3);
            CartelMadera.DibujarTexto("AJUSTES", centroX, CentroFila(0), 60, CartelMadera.ColorNeon);
            CartelMadera.DibujarTexto("VOLUMEN: " + _volumen * 10 + "%", centroX, CentroFila(1), 40, CartelMadera.ColorTexto);
            DibujarBarraVolumen();

            CartelMadera.DibujarBoton(BajarVolumen, "-", _mousePos);
            CartelMadera.DibujarBoton(SubirVolumen, "+", _mousePos);
            CartelMadera.DibujarBoton(Volver, "VOLVER", _mousePos);
        }

        public void Enter()
        {
            // Arranca la música si estaba parada, o la deja seguir si vienes de otra pantalla de menú
            controladorServicios.GetService<SoundLoader>().PlayMusic(SoundAssets.SoundID.MenuMusic);
        }

        public void Exit()
        {
            _bg.Unload(); //Libera el lienzo de la VRAM al salir de la escena
        }

        //Sube o baja el volumen de todo el juego (musica y efectos)
        private void CambiarVolumen(int cambio)
        {
            _volumen = Math.Clamp(_volumen + cambio, 0, VOLUMEN_MAX);
            Raylib.SetMasterVolume(_volumen / (float)VOLUMEN_MAX);
        }

        //Un bloque por cada punto de volumen: encendidos los activos, oscuros los demas
        private void DibujarBarraVolumen()
        {
            int ancho = VOLUMEN_MAX * TAM_BLOQUE + (VOLUMEN_MAX - 1) * HUECO;
            int x = (SCREEN_WIDTH - ancho) / 2;
            int y = CentroFila(2) - TAM_BLOQUE / 2;

            for (int i = 0; i < VOLUMEN_MAX; i++)
            {
                Color color = i < _volumen ? CartelMadera.ColorNeon : ColorBloqueVacio;
                Raylib.DrawRectangle(x + i * (TAM_BLOQUE + HUECO), y, TAM_BLOQUE, TAM_BLOQUE, color);
            }
        }

        //Altura del centro de cada una de las tres tablas del cartel
        private int CentroFila(int fila)
        {
            return (int)(_panel.Y + _panel.Height / 3 * (fila + 0.5f));
        }

    }
}