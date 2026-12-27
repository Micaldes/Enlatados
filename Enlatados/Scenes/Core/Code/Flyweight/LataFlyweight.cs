using Raylib_cs;

namespace Enlatados.Scenes.Core.Code.Flyweight
{
    public class LataFlyweight //Estado intrínseco
    {
        private readonly int vidaInicial;
        private readonly float escala; // Escala visual
        private readonly float speed;
        private readonly Texture2D texturaLata;
        private readonly int anchoEscalado;
        private readonly int altoEscalado;
        private readonly bool hasTimeBonus;
        //atributo que indica el puntaje
        //atributo que indica el tiempo que se añade
        private readonly TipoLata tipo;

        public LataFlyweight(TipoLata tipo, Texture2D texturaLata, float speed, int vidaInicial, float escala, bool hasTimeBonus)
        {
            this.texturaLata = texturaLata;
            this.speed = this.speed = speed * (Raylib.GetScreenHeight() / 1080f);
            this.vidaInicial = vidaInicial;
            this.escala = escala * (Raylib.GetScreenHeight() / 1080f);//ajuste segun resolucion

            anchoEscalado = (int)(texturaLata.Width * escala);
            altoEscalado = (int)(texturaLata.Height * escala);

            this.tipo = tipo;
            this.hasTimeBonus = hasTimeBonus;
        }

        public int getVidaInicial()
        {
            return vidaInicial;
        }

        public float getEscala()
        {
            return escala;
        }

        public float getSpeed()
        {
            return speed;
        }

        public Texture2D getTexturaLata()
        {
            return texturaLata;
        }

        public int getAnchoEscalado()
        {
            return anchoEscalado;
        }

        public int getAltoEscalado()
        {
            return altoEscalado;
        }

        public TipoLata getTipo()
        {
            return tipo;
        }

        public bool getHasTimeBonus() {
            return hasTimeBonus;
        }
    }
}