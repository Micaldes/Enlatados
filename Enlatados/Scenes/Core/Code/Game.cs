using Enlatados.Scenes.Core.Code.Command;
using Enlatados.Scenes.Core.Code.Flyweight;
using Enlatados.Scenes.Core.Code.HUD;
using Enlatados.Scenes.Core.Code.ObjectPool;
using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Prototype;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Enlatados.Scenes.Results; //la carpeta de resultados esta ahi
//using System.Windows.Input;
using Enlatados.Scenes.Core.Code.Interfaces;
using static ImageAssets.ImageID;

namespace Enlatados.Scenes.Core.Code
{
    public class Game : IScenesState
    {
        public States StateID { get; } = States.State_Core;
        public StateManager StateManagement { get; set; } = StateManager.getInstance();
        ServiceLocator controladorServicios = ServiceLocator.getInstance(); //Instancia unica y globalmente accesible
        private const float deltaFijo = 1f / 60f;
        private int SCREEN_WIDTH = Raylib.GetScreenWidth();
        private int SCREEN_HEIGHT = Raylib.GetScreenHeight();

        private LataPool _latas = null!; //Instancia del object pool
        private float _spawnTimer = 0f;
        private const float SPAWN_INTERVAL = 1.5f;

        
        // ================= COMANDOS =================
        // Aquí se crean los comandos y se asignan a su receiver

        private ICommand comandoDisparo = null!;



        private Player _player;
        private StaticObject _bg;
        private Cronometro _reloj;
        private Puntaje _puntos;

        private List<IPrototype> lista_Prototipos;
        private int[] pesos = { 2, 2, 2, 3, 2 }; //probabilidad de cada lata


        public void Enter()
        {

            // Registramos el sistema de sonido como observador de los eventos del jugador
            SoundLoader soundSystem = controladorServicios.GetService<SoundLoader>();

            // Corta la música del menú al entrar a jugar
            controladorServicios.GetService<SoundLoader>().StopMusic(SoundAssets.SoundID.MenuMusic);

            //Inicio la musica de juego
            controladorServicios.GetService<SoundLoader>().PlayMusic(SoundAssets.SoundID.GameMusic);

           
            // Inicialización de entidades y escenario
            _player = new Player(new Vector2(0, 0), controladorServicios.GetService<ImageLoader>().GetTexture(Cursor));
            comandoDisparo = new ShootCommand(_player); //Estamos instanciado y asignando el receiver
            _player.InputComponent.setCommand(comandoDisparo); //le pasamos el comando al invoker
            _bg = new StaticObject(new Vector2(0, 0), controladorServicios.GetService<ImageLoader>().GetTexture(Background), SCREEN_WIDTH, SCREEN_HEIGHT);
            _reloj = new Cronometro();
            _puntos = new Puntaje();

            //Aquí añadiremos las variantes
            lista_Prototipos = new List<IPrototype>()
            {
              new Lata(TipoLata.Normal), // Tipo A: estándar (5 HP, sin efecto extra)
              new Lata(TipoLata.NormalRapida), // Variante rápida de estándar
              new Lata(TipoLata.Fabada), // Tipo D: fabada (1 HP, explosiva, +5 pts)
              new Lata(TipoLata.Energetica), // Tipo C: bebida energética (1 HP, +5 s)
              new Lata(TipoLata.Cerveza) // Tipo B: cerveza (4 HP, más pequeña, doble puntos
            };
        

            Texture2D texturaLata = controladorServicios.GetService<ImageLoader>().GetTexture(LataNormal1);
            // _latas = new LataPool(13, texturaLata, 250f);
            _latas = new LataPool(13, lista_Prototipos, pesos);
           

            // Ocultamos el cursor del sistema para mostrar solo la mira
            Raylib.HideCursor();

            // Conexión de observadores entre jugador, latas y cronómetro
            for (int i = 0; i < _latas.coleccion.Count(); i++)
            {
                _player.AddObserver(_latas.coleccion[i]);
                _latas.coleccion[i].AddObserver(_reloj);
                _latas.coleccion[i].AddObserver(_puntos);
            }

            _player.AddObserver(soundSystem);
        }

        public void HandleInput()
        {
            _player.Input();
        }

        public void Update()
        {
            _player.Update(deltaFijo);
            _reloj.Update(deltaFijo);
            _puntos.Update(deltaFijo);

            //podriamos hacerlo con el patron observer, siendo el reloj el sujeto y Game el observador
            //pero pudiendo acceder con un getter, hemos preferido de esta forma
            if (_reloj.getFinished())
            {
                controladorServicios.GetService<DataLoader>().GuardarResultado(_puntos.GetPuntos());

                StateManagement.changeState(States.State_Results);
                return;
            }

            // Temporizador de aparición
            _spawnTimer += deltaFijo;
            if (_spawnTimer >= SPAWN_INTERVAL)
            {
                Lata lataLibre = _latas.getNextAvailable();

                _spawnTimer = 0f;
            }

            // Movimiento y reciclaje al salir por abajo
            foreach (Lata lata in _latas.coleccion)
            {
                if (lata.isActive())
                {
                    if (lata.ExplosionComponent.IsExploding)
                    {
                        lata.ExplosionComponent.Update(deltaFijo);
                    }
                    else
                    {
                        lata.Update(deltaFijo);
                        if (lata.MovementComponent.position.Y > Raylib.GetScreenHeight()+100) //no desaparece en el límite inferior porque si no desaparecería al aparecer
                        {
                            lata.setInactive();
                        }
                    }
                }
            }
        }

        public void Render()
        {
            _bg.Render();

            foreach (Lata lata in _latas.coleccion)
            {
                if (lata.isActive())
                {
                    lata.Render();
                }
            }

            _player.Render();
            _reloj.Render();
            _puntos.Render();
        }

        public void Exit()
        {
            // Restauramos el cursor para los menús y desvinculamos observadores
            Raylib.ShowCursor();
            //Inicio la musica de juego
            controladorServicios.GetService<SoundLoader>().StopMusic(SoundAssets.SoundID.GameMusic);
            _bg.Unload();
        }

        
    }
}