using System.Numerics;
using Raylib_cs;

namespace Enlatados.Scenes
{
    //Dibuja los carteles y botones de madera de los menús
    public static class CartelMadera
    {
        // ESTETICA (cambia aquí los colores)
        private static readonly Color ColorMadera = new Color(150, 84, 44, 255);
        private static readonly Color ColorMaderaClara = new Color(196, 122, 68, 255);  // Canto de arriba
        private static readonly Color ColorMaderaOscura = new Color(108, 58, 32, 255);  // Canto de abajo
        private static readonly Color ColorBorde = new Color(48, 26, 18, 255);
        public static readonly Color ColorTexto = new Color(255, 236, 200, 255);
        public static readonly Color ColorNeon = new Color(255, 214, 92, 255);          // Titulos y raton encima
        // Madera oscurecida con el raton encima
        private static readonly Color HoverMadera = new Color(92, 48, 26, 255);
        private static readonly Color HoverMaderaClara = new Color(128, 70, 38, 255);
        private static readonly Color HoverMaderaOscura = new Color(66, 33, 18, 255);
        private static readonly Color ColorSombra = new Color(20, 10, 6, 120);
        private static int PIXEL => (int)(4 * Raylib.GetScreenHeight() / 1080f);       // Tamaño de cada "pixel", parecido al del fondo
        private static int TAM_TEXTO => (int)(30 * Raylib.GetScreenHeight() / 1080f);  // Multiplo de 10 para que la letra se vea nitida

        //Dibuja un boton como un cartel de madera pixelado, con texto centrado
        public static void DibujarBoton(Rectangle area, string texto, Vector2 mousePos)
        {
            bool encima = Raylib.CheckCollisionPointRec(mousePos, area);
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

            DibujarTexto(texto, x + w / 2, y + h / 2, TAM_TEXTO, colorTexto);
        }

        //Dibuja un cartel grande dividido en varias tablas
        public static void DibujarPanel(Rectangle area, int tablas)
        {
            int x = (int)area.X, y = (int)area.Y, w = (int)area.Width, h = (int)area.Height;
            DibujarBloque(x + PIXEL, y + PIXEL, w, h, ColorSombra);
            DibujarBloque(x, y, w, h, ColorBorde);

            int ix = x + PIXEL, iy = y + PIXEL, iw = w - PIXEL * 2, ih = h - PIXEL * 2;
            Raylib.DrawRectangle(ix, iy, iw, ih, ColorMadera);

            // Juntas entre tablas
            for (int i = 1; i < tablas; i++)
            {
                Raylib.DrawRectangle(ix, iy + ih * i / tablas, iw, PIXEL, ColorMaderaOscura);
            }

            Raylib.DrawRectangle(ix, iy, iw, PIXEL, ColorMaderaClara);
            Raylib.DrawRectangle(ix, iy + ih - PIXEL, iw, PIXEL, ColorMaderaOscura);

            // Clavos en las esquinas
            int izq = ix + PIXEL * 2, der = ix + iw - PIXEL * 3;
            int arriba = iy + PIXEL * 2, abajo = iy + ih - PIXEL * 3;
            Raylib.DrawRectangle(izq, arriba, PIXEL, PIXEL, ColorTexto);
            Raylib.DrawRectangle(der, arriba, PIXEL, PIXEL, ColorTexto);
            Raylib.DrawRectangle(izq, abajo, PIXEL, PIXEL, ColorTexto);
            Raylib.DrawRectangle(der, abajo, PIXEL, PIXEL, ColorTexto);
        }

        //Texto centrado en un punto, con una sombra para que se lea mejor
        public static void DibujarTexto(string texto, int centroX, int centroY, int tam, Color color)
        {
            int x = centroX - Raylib.MeasureText(texto, tam) / 2;
            int y = centroY - tam / 2;
            int sombra = tam / 10;
            Raylib.DrawText(texto, x + sombra, y + sombra, tam, ColorBorde);
            Raylib.DrawText(texto, x, y, tam, color);
        }

        //Rectangulo con las esquinas recortadas un "pixel"
        private static void DibujarBloque(int x, int y, int w, int h, Color color)
        {
            Raylib.DrawRectangle(x + PIXEL, y, w - PIXEL * 2, PIXEL, color);
            Raylib.DrawRectangle(x, y + PIXEL, w, h - PIXEL * 2, color);
            Raylib.DrawRectangle(x + PIXEL, y + h - PIXEL, w - PIXEL * 2, PIXEL, color);
        }
    }
}