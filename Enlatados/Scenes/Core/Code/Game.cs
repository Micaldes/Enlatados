using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Raylib_cs;
using static ImageAssets.ImageID;
using Enlatados.Scenes.Core.Code.HUD;
using Enlatados.Scenes.Core.Code.ObjectPool;
using Enlatados.Scenes.Core.Code.Objects;
using Enlatados.Scenes.Core.Code.Prototype;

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

        private LataPool _latas; //Instancia del object pool
        private float _spawnTimer = 0f;
        private const float SPAWN_INTERVAL = 1.5f;

        private Player _player;
        private StaticObject _bg;
        private Cronometro _reloj;

        private List<IPrototype> lista_Prototipos;
      

        public void Enter()
        {

            //Aquí las texturas para las variantes de las latas

            Texture2D texNormal = controladorServicios.GetService<ImageLoader>().GetTexture(LataNormal1);
            Texture2D texCerveza = controladorServicios.GetService<ImageLoader>().GetTexture(Cerveza);
            Texture2D texFabada = controladorServicios.GetService<ImageLoader>().GetTexture(Fabada);
            Texture2D texEnergia = controladorServicios.GetService<ImageLoader>().GetTexture(BebidaEnergetica);


            // Registramos el sistema de sonido como observador de los eventos del jugador
            SoundLoader soundSystem = controladorServicios.GetService<SoundLoader>();

            // Corta la música del menú al entrar a jugar
            controladorServicios.GetService<SoundLoader>().StopMusic(SoundAssets.SoundID.MenuMusic);

            //Inicio la musica de juego
            controladorServicios.GetService<SoundLoader>().PlayMusic(SoundAssets.SoundID.GameMusic);

           
            // Inicialización de entidades y escenario
            _player = new Player(new Vector2(0, 0), controladorServicios.GetService<ImageLoader>().GetTexture(Cursor));
            _bg = new StaticObject(new Vector2(0, 0), controladorServicios.GetService<ImageLoader>().GetTexture(Background), SCREEN_WIDTH, SCREEN_HEIGHT);
            _reloj = new Cronometro();

            //Aquí añadiremos las variantes
            lista_Prototipos = new List<IPrototype>()
            { 
                new Lata(texNormal, 150), // Tipo A: estándar (5 HP, sin efecto extra)
                new Lata(texNormal, 250f, 1), // Variante rápida de estándar
                new Lata(texFabada, 150f, 1), // Tipo B: cerveza (4 HP, más pequeña, doble puntos)
                new Lata(texEnergia, 250f, 1), // Tipo C: bebida energética (1 HP, +5 s)
                new Lata(texCerveza, 150f, 4, 0.04f) // Tipo D: fabada (1 HP, explosiva, +5 pts)
            };
        

            Texture2D texturaLata = controladorServicios.GetService<ImageLoader>().GetTexture(LataNormal1);
            // _latas = new LataPool(13, texturaLata, 250f);
            _latas = new LataPool(13, lista_Prototipos);
           

            // Ocultamos el cursor del sistema para mostrar solo la mira
            Raylib.HideCursor();

            // Conexión de observadores entre jugador, latas y cronómetro
            for (int i = 0; i < _latas.coleccion.Count(); i++)
            {
                _player.AddObserver(_latas.coleccion[i]);
                _latas.coleccion[i].AddObserver(_reloj);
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
                        if (lata.MovementComponent.position.Y > Raylib.GetScreenHeight())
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