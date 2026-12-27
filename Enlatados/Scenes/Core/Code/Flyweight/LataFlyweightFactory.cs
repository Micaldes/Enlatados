using Raylib_cs;
using System;
using System.Collections.Generic;
using static ImageAssets.ImageID;

namespace Enlatados.Scenes.Core.Code.Flyweight
{
    public class LataFlyweightFactory
    {
        ServiceLocator controladorServicios = ServiceLocator.getInstance();

        //Aquí las texturas para las variantes de las latas
        private Texture2D texNormal;
        private Texture2D texCerveza;
        private Texture2D texFabada;
        private Texture2D texEnergia;


        //Patron Singleton

        private LataFlyweightFactory()
        {
            ImageLoader imagenes = controladorServicios.GetService<ImageLoader>();
            texNormal = imagenes.GetTexture(LataNormal1);
            texCerveza = imagenes.GetTexture(Cerveza);
            texFabada = imagenes.GetTexture(Fabada);
            texEnergia = imagenes.GetTexture(BebidaEnergetica);
        }


        private static LataFlyweightFactory? instance;
        public static LataFlyweightFactory getInstance()
        {

            if(instance == null)
            {
                instance = new LataFlyweightFactory();
            }
            return instance;
        }


        //Almacen de objetos flyweight (uno por tipo de lata)
        private Dictionary<TipoLata, LataFlyweight> almacen = new Dictionary<TipoLata, LataFlyweight>();

       



        public LataFlyweight getFlyweight(TipoLata tipo)
        {
            if (almacen.ContainsKey(tipo))
            {
                return almacen[tipo];
            }

            //Si no está, lo crea y lo devuelve
            LataFlyweight nuevo;

            switch (tipo)
            {
                case TipoLata.Normal:
                    nuevo = new LataFlyweight(tipo, texNormal, 350f, 5, 0.05f,false);
                    break;

                case TipoLata.NormalRapida:
                    nuevo = new LataFlyweight(tipo, texNormal, 350f, 1, 0.05f, false);
                    break;

                case TipoLata.Cerveza:
                    nuevo = new LataFlyweight(tipo, texCerveza, 350f, 4, 0.04f, false);
                    break;

                case TipoLata.Fabada:
                    nuevo = new LataFlyweight(tipo, texFabada, 350f, 1, 0.05f, false);
                    break;

                case TipoLata.Energetica:
                    nuevo = new LataFlyweight(tipo, texEnergia, 350f, 2, 0.05f, true);
                    break;

                default:
                    throw new ArgumentException("Tipo de lata desconocido: " + tipo);
            }

            almacen.Add(tipo, nuevo);
            return nuevo;
        }
    }
}