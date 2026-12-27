using Enlatados.Scenes.Core.Code.Objects.Components;
using Enlatados.Scenes.Core.Code.Interfaces;
using Enlatados.Scenes.Core.Code.Prototype;
using Raylib_cs;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Enlatados.Scenes.Core.Code.Flyweight;

namespace Enlatados.Scenes.Core.Code.Objects
{
    //Context del patrón Flyweight: guarda el estado extrínseco (propio de cada lata)
    public class Lata : GameObject, ISubject<EventId>, IObserver<EventId>, IPooleableObject, IPrototype
    {
        ServiceLocator controladorServicios;
        SoundLoader soundSystem;

        public LataExplosionComponent ExplosionComponent { get; set; }

        //Referencia al estado intrínseco (compartido por todas las latas del mismo tipo)
        private LataFlyweight intrinsicState;

        //Estado extrínseco
        private int lataVida; //Vida que le queda a esta lata
        private bool active;
        

        //Parpadeo blanco al recibir un impacto
        private const double DURACION_FLASH = 0.08;
        private double _flashHasta = 0; //Momento en el que se apaga el destello

        //El RenderComponent lo consulta para pintar la lata en blanco
        public bool EstaDestellando()
        {
            return Raylib.GetTime() < _flashHasta;
        }

        public Lata(TipoLata tipo)
        {
            //La lata pide su flyweight a la factoría, así el cliente (Game) solo conoce el tipo
            this.intrinsicState = LataFlyweightFactory.getInstance().getFlyweight(tipo);
            this.lataVida = intrinsicState.getVidaInicial();

            controladorServicios = ServiceLocator.getInstance();
            soundSystem = controladorServicios.GetService<SoundLoader>();
            Texture2D ExplosionTexture = controladorServicios.GetService<ImageLoader>().GetTexture(ImageAssets.ImageID.Explosion); //Aqui textura explosion
            ExplosionComponent = new LataExplosionComponent(this, ExplosionTexture);

            MovementComponent = new LataMovementComponent(Vector2.Zero, intrinsicState.getSpeed(), intrinsicState.getAnchoEscalado() * 0.5f, this);
            RenderComponent = new RenderComponent(intrinsicState.getTexturaLata(), this, intrinsicState.getEscala());

            active = false;
        }

        public bool isActive()
        {
            return active;
        }

        public void setActive()
        {
            if (RenderComponent is RenderComponent)
            {

                float posX = Random.Shared.Next(intrinsicState.getAnchoEscalado(), Raylib.GetScreenWidth() - intrinsicState.getAnchoEscalado());
                float posY = Raylib.GetScreenHeight() + intrinsicState.getAltoEscalado(); // Empieza justo por debajo del borde inferior
                if (MovementComponent is LataMovementComponent mc)
                {
                    mc.position = new Vector2(posX, posY);
                    mc.Reset(); //Para que no salga del pool con el impulso anterior
                }
            }
            active = true;
            lataVida = intrinsicState.getVidaInicial(); //Al salir del pool recupera la vida de su tipo
            _flashHasta = 0; //Para que no salga del pool destellando
        }

        public void setInactive()
        {
            active = false;
            if (RenderComponent is RenderComponent rc)
            {
                rc.texture = intrinsicState.getTexturaLata(); //Recupera su textura tras la explosion
            }
        }

        public void RecibirImpacto()
        {
            NotifyObservers(EventId.Impacts);  //Asi el soundLoader ejecutará el sonido
            lataVida -= 1;
            _flashHasta = Raylib.GetTime() + DURACION_FLASH;   //La lata destella en blanco un instante

            if (lataVida == 0)
            {
                ExplosionComponent.Explode();
                NotifyObservers(EventId.LataDestroyed);
                if (intrinsicState.getHasTimeBonus()) //si la lata suma tiempo
                {
                    NotifyObservers(EventId.BonusTimeDestroyed);
                }
                //setInactive(); Lo hará explosion Component al terminar la explosion
            }
            else if (MovementComponent is LataMovementComponent mc)
            {
                //LLamada a su componente de movimiento que hara el efecto de empuje de la lata
                mc.ApplyHitImpulse(Raylib.GetMousePosition());
            }
        }

        //Metodos del ISubject

        List<IObserver<EventId>> observadores = new List<IObserver<EventId>>(); //observadores de eventos
        public void AddObserver(IObserver<EventId> observer)
        {
            observadores.Add(observer);

        }
        public void RemoveObserver(IObserver<EventId> observer)
        {
            observadores.Remove(observer);
        }
        public void NotifyObservers(EventId data)
        {
            foreach (IObserver<EventId> observer in observadores)
            {
                observer.OnUpdate(data);
            }
        }

        //Metodos del Observador
        public void OnUpdate(EventId data)
        {

            if (!active || ExplosionComponent.IsExploding)
            {
                return; //Ni lo comprueba
            }

            if (data == EventId.PlayerShoots)
            {
                // Centramos el rectángulo en MovementComponent.position para igualar DrawTexturePro con origin centrado
                Vector2 centro = MovementComponent.position;
                Rectangle lataRect = new Rectangle(
                    centro.X - intrinsicState.getAnchoEscalado() * 0.5f,
                    centro.Y - intrinsicState.getAltoEscalado() * 0.5f,
                    intrinsicState.getAnchoEscalado(),
                    intrinsicState.getAltoEscalado()
                );

                // Comprobar si mousePos está dentro de las dimensiones de la lata (con un ligero margen circular/rectángulo)
                Vector2 mousePos = Raylib.GetMousePosition();
                float radio = MathF.Min(intrinsicState.getAnchoEscalado(), intrinsicState.getAltoEscalado()) * 0.55f;
                bool impacto = Raylib.CheckCollisionPointRec(mousePos, lataRect)
                    || Raylib.CheckCollisionPointCircle(mousePos, centro, radio);

                if (impacto)
                {
                    RecibirImpacto();
                }
            }
        }


        //Métodos del Prototype

        public IPrototype clone()
        {
            //La factoría devuelve el mismo flyweight para el mismo tipo, así que la copia lo comparte
            return new Lata(intrinsicState.getTipo()); //Devuelve latas idénticas
        }
    }
}