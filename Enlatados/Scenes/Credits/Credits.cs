using System;
using System.Numerics;
using Raylib_cs;
using static ImageAssets.ImageID;


namespace Enlatados.Scenes.Credits
{
    public class Credits : IScenesState
    {
        public States StateID { get; } = States.State_Credits;
        public StateManager StateManagement { get; set; } = StateManager.getInstance();
        ServiceLocator controladorServicios = ServiceLocator.getInstance(); //Instancia unica y globalmente accesible
        private int SCREEN_WIDTH = Raylib.GetScreenWidth();
        private int SCREEN_HEIGHT = Raylib.GetScreenHeight();

        private StaticObject _bg;

        private string _titulo = "CREDITOS";
        private string _nombre1 = "Javier Arcas Calvo";
        private string _nombre2 = "Yoel Rodríguez Quiroga";
        private string _nombre3 = "Miguel Caldés García";
        private string _nombre4 = "Felipe Owen Zhu Zhang";
        private string _volver = "VOLVER";

        private int _tamTitulo = 60;
        private int _tamNombre = 40; // Multiplo de 10 para que la letra se vea nitida

        // AREAS del cartel y del boton
        private Rectangle _panel;
        private Rectangle Volver;

        private Vector2 _mousePos;

        public Credits()
        {


            _bg = new StaticObject(
                new Vector2(0, 0),
                controladorServicios.GetService<ImageLoader>().GetTexture(MenuEnlatados),
                SCREEN_WIDTH,
                SCREEN_HEIGHT
            );

            _panel = new Rectangle((SCREEN_WIDTH - 700) / 2, SCREEN_HEIGHT * 0.25f, 700, SCREEN_HEIGHT * 0.5f);
            Volver = new Rectangle((SCREEN_WIDTH - 200) / 2, SCREEN_HEIGHT * 0.80f, 200, 50);
        }

        public void Enter()
        {
            // Arranca la música si estaba parada, o la deja seguir si vienes de otra pantalla de menú
            controladorServicios.GetService<SoundLoader>().PlayMusic(SoundAssets.SoundID.MenuMusic);
        }

        public void HandleInput()
        {
            bool sobreVolver = Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), Volver);

            if (Raylib.IsKeyPressed(KeyboardKey.Escape) ||
               (Raylib.IsMouseButtonPressed(MouseButton.Left) && sobreVolver))
            {
                StateManagement.changeState(States.State_Menu);
            }
        }

        public void Update()
        {
            _mousePos = Raylib.GetMousePosition();
        }

        public void Render()
        {
            _bg.Render();

            // Cartel con cinco tablas: el titulo y los cuatro nombres
            CartelMadera.DibujarPanel(_panel, 5);
            DibujarFila(0, _titulo, _tamTitulo, CartelMadera.ColorNeon);
            DibujarFila(1, _nombre1, _tamNombre, CartelMadera.ColorTexto);
            DibujarFila(2, _nombre2, _tamNombre, CartelMadera.ColorTexto);
            DibujarFila(3, _nombre3, _tamNombre, CartelMadera.ColorTexto);
            DibujarFila(4, _nombre4, _tamNombre, CartelMadera.ColorTexto);

            CartelMadera.DibujarBoton(Volver, _volver, _mousePos);
        }

        //Escribe un texto centrado en una de las tablas del cartel
        private void DibujarFila(int fila, string texto, int tam, Color color)
        {
            float altoFila = _panel.Height / 5;
            int centroX = (int)(_panel.X + _panel.Width / 2);
            int centroY = (int)(_panel.Y + altoFila * (fila + 0.5f));
            CartelMadera.DibujarTexto(texto, centroX, centroY, tam, color);
        }

        public void Exit()
        {
            _bg.Unload(); //Libera el lienzo de la VRAM al salir de la escena
        }
    }
}