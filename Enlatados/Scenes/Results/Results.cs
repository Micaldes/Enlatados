using System;
using System.Numerics;
using Raylib_cs;
using static ImageAssets.ImageID;

namespace Enlatados.Scenes.Results
{
    public class Results : IScenesState
    {
        public States StateID { get; } = States.State_Results;
        public StateManager StateManagement { get; set; } = StateManager.getInstance();
        ServiceLocator controladorServicios = ServiceLocator.getInstance(); //Instancia unica y globalmente accesible
        private int SCREEN_WIDTH = Raylib.GetScreenWidth();
        private int SCREEN_HEIGHT = Raylib.GetScreenHeight();

        private StaticObject _bg;

        private Rectangle _panel;
        private Rectangle Volver;

        private string _titulo = "FIN DE PARTIDA";
        private string _nomResultados = "PUNTUACIÓN: ";
        private int _tamTitulo = 60;
        private int _tamTexto = 50;
        private List<int> _mejoresResultados; //lista de los 5 primeros resultados del json

        private Vector2 _mousePos;
        String _puntos;

        public Results() {
            _bg = new StaticObject(
                new Vector2(0, 0),
                controladorServicios.GetService<ImageLoader>().GetTexture(MenuEnlatados),
                SCREEN_WIDTH,
                SCREEN_HEIGHT
            );

            _panel = new Rectangle((SCREEN_WIDTH - 700) / 2, SCREEN_HEIGHT * 0.25f, 700, SCREEN_HEIGHT * 0.5f);
            Volver = new Rectangle((SCREEN_WIDTH - 200) / 2, SCREEN_HEIGHT * 0.80f, 200, 50);
            _puntos = GetPuntos();
            _mejoresResultados = controladorServicios.GetService<DataLoader>().GetMejoresResultados();
        }

        public void Enter()
        {
        }

        public void Exit()
        {
            _bg.Unload(); //Libera el lienzo de la VRAM al salir de la escena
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

        public void Render()
        {
            _bg.Render();


            // Cartel con cinco tablas: el titulo y los cuatro nombres
            CartelMadera.DibujarPanel(_panel, 8);
            DibujarFila(0, _titulo, _tamTitulo, CartelMadera.ColorNeon);
            DibujarFila(1, _nomResultados + _puntos, _tamTexto, CartelMadera.ColorNeon);
            DibujarFila(2, "TOP 5:", _tamTexto, CartelMadera.ColorNeon);

            for (int i=0; i < _mejoresResultados.Count; i++)
            {
                DibujarFila(i + 3, (i + 1) + ". " + _mejoresResultados[i], 35, CartelMadera.ColorTexto);
            }

            CartelMadera.DibujarBoton(Volver, "VOLVER", _mousePos);
        }

        public string GetPuntos()
        {
            return controladorServicios.GetService<DataLoader>().GetUltimoResultado().ToString();
        }

        private void DibujarFila(int fila, string texto, int tam, Color color)
        {
            float altoFila = _panel.Height / 8;
            int centroX = (int)(_panel.X + _panel.Width / 2);
            int centroY = (int)(_panel.Y + altoFila * (fila + 0.5f));
            CartelMadera.DibujarTexto(texto, centroX, centroY, tam, color);
        }

        public void Update()
        {
            _mousePos = Raylib.GetMousePosition();
        }
    }
}
