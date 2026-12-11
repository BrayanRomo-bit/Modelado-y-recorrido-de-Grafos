using System.Drawing.Drawing2D;
using System.Drawing.Text;
using Modelado_y_recorrido_de_Grafos.Algoritmos;
using Modelado_y_recorrido_de_Grafos.Modelos;

namespace Modelado_y_recorrido_de_Grafos.Renderizado
{
    public class RenderizadorGrafo
    {
        public void Dibujar(Graphics g, Rectangle area, GrafoPonderado grafo, ResultadoDijkstra? resultado)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.FromArgb(248, 250, 252));

            if (area.Width < 40 || area.Height < 40)
            {
                return;
            }

            DibujarCuadriculaFondo(g, area);

            if (grafo.Nodos.Count == 0)
            {
                using var fuenteVacio = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var pincelVacio = new SolidBrush(Color.FromArgb(100, 116, 139));
                var formatoVacio = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString("Grafo vacio. Agregue nodos y rutas o presione Cargar Ejemplo.", fuenteVacio, pincelVacio, area, formatoVacio);
                return;
            }

            int margenX = Math.Max(42, area.Width / 12);
            int margenSuperior = Math.Max(52, area.Height / 8);
            int margenInferior = Math.Max(44, area.Height / 9);
            int anchoUtil = Math.Max(1, area.Width - (margenX * 2));
            int altoUtil = Math.Max(1, area.Height - margenSuperior - margenInferior);
            int radio = Math.Clamp(Math.Min(area.Width, area.Height) / 22, 16, 25);

            var posiciones = new Dictionary<NodoGrafo, PointF>();
            foreach (NodoGrafo nodo in grafo.Nodos)
            {
                float x = area.Left + margenX + (float)(nodo.PosX * anchoUtil);
                float y = area.Top + margenSuperior + (float)(nodo.PosY * altoUtil);
                posiciones[nodo] = new PointF(x, y);
            }

            var aristasOptimas = ObtenerAristasEnRuta(resultado);
            var nodosOptimos = resultado != null && resultado.ExisteRuta
                ? new HashSet<string>(resultado.RutaOptima, StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var plumaNormal = new Pen(Color.FromArgb(148, 163, 184), 2.2F);
            using var plumaOptima = new Pen(Color.FromArgb(16, 145, 110), 4.2F);
            using var fuentePeso = new Font("Segoe UI", 8.4F, FontStyle.Bold);
            using var fondoPesoNormal = new SolidBrush(Color.White);
            using var fondoPesoOptimo = new SolidBrush(Color.FromArgb(236, 253, 245));
            using var bordePesoNormal = new Pen(Color.FromArgb(203, 213, 225), 1F);
            using var bordePesoOptimo = new Pen(Color.FromArgb(16, 145, 110), 1.4F);
            using var textoPesoNormal = new SolidBrush(Color.FromArgb(51, 65, 85));
            using var textoPesoOptimo = new SolidBrush(Color.FromArgb(6, 95, 70));

            foreach (AristaGrafo arista in grafo.Aristas)
            {
                PointF p1 = posiciones[arista.Origen];
                PointF p2 = posiciones[arista.Destino];
                bool esOptima = EsAristaOptima(arista, aristasOptimas);

                g.DrawLine(esOptima ? plumaOptima : plumaNormal, p1, p2);

                PointF medio = new((p1.X + p2.X) / 2F, (p1.Y + p2.Y) / 2F);
                string etiqueta = $"{arista.Peso:0.##} km";
                SizeF tamTexto = g.MeasureString(etiqueta, fuentePeso);
                var rectEtiqueta = new RectangleF(
                    medio.X - (tamTexto.Width / 2F) - 5F,
                    medio.Y - (tamTexto.Height / 2F) - 2F,
                    tamTexto.Width + 10F,
                    tamTexto.Height + 4F);

                g.FillRectangle(esOptima ? fondoPesoOptimo : fondoPesoNormal, rectEtiqueta);
                g.DrawRectangle(esOptima ? bordePesoOptimo : bordePesoNormal, rectEtiqueta.X, rectEtiqueta.Y, rectEtiqueta.Width, rectEtiqueta.Height);
                g.DrawString(
                    etiqueta,
                    fuentePeso,
                    esOptima ? textoPesoOptimo : textoPesoNormal,
                    rectEtiqueta.X + 5F,
                    rectEtiqueta.Y + 2F);
            }

            using var fuenteNodo = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            using var fuenteEtiqueta = new Font("Segoe UI", 8.6F, FontStyle.Bold);
            using var pincelTextoNombre = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var fondoNombre = new SolidBrush(Color.FromArgb(230, 255, 255, 255));
            using var pincelSombra = new SolidBrush(Color.FromArgb(28, 15, 23, 42));
            var formatoCentro = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            foreach (NodoGrafo nodo in grafo.Nodos)
            {
                PointF centro = posiciones[nodo];
                (Color colorNodo, Color colorBorde) = ObtenerColoresNodo(nodo.Nombre, resultado, nodosOptimos);

                var rectSombra = new RectangleF(
                    centro.X - radio + 2F,
                    centro.Y - radio + 3F,
                    radio * 2F,
                    radio * 2F);

                var rectNodo = new RectangleF(
                    centro.X - radio,
                    centro.Y - radio,
                    radio * 2F,
                    radio * 2F);

                g.FillEllipse(pincelSombra, rectSombra);

                using var pincelNodo = new SolidBrush(colorNodo);
                using var plumaBorde = new Pen(colorBorde, 2.6F);
                g.FillEllipse(pincelNodo, rectNodo);
                g.DrawEllipse(plumaBorde, rectNodo);

                string iniciales = nodo.Nombre.Length <= 3
                    ? nodo.Nombre.ToUpperInvariant()
                    : nodo.Nombre.Substring(0, 3).ToUpperInvariant();

                using var pincelInicial = new SolidBrush(Color.White);
                g.DrawString(iniciales, fuenteNodo, pincelInicial, rectNodo, formatoCentro);

                SizeF tamNombre = g.MeasureString(nodo.Nombre, fuenteEtiqueta);
                var rectNombre = new RectangleF(
                    centro.X - (tamNombre.Width / 2F) - 4F,
                    centro.Y + radio + 4F,
                    tamNombre.Width + 8F,
                    tamNombre.Height + 1F);
                g.FillRectangle(fondoNombre, rectNombre);
                g.DrawString(
                    nodo.Nombre,
                    fuenteEtiqueta,
                    pincelTextoNombre,
                    rectNombre.X + 4F,
                    rectNombre.Y);
            }

            DibujarLeyenda(g, area);
        }

        private static void DibujarCuadriculaFondo(Graphics g, Rectangle area)
        {
            using var pincelPunto = new SolidBrush(Color.FromArgb(226, 232, 240));
            const int paso = 24;
            for (int x = area.Left + paso; x < area.Right; x += paso)
            {
                for (int y = area.Top + paso; y < area.Bottom; y += paso)
                {
                    g.FillRectangle(pincelPunto, x, y, 2, 2);
                }
            }
        }

        private static void DibujarLeyenda(Graphics g, Rectangle area)
        {
            using var fondo = new SolidBrush(Color.FromArgb(245, 255, 255, 255));
            using var borde = new Pen(Color.FromArgb(203, 213, 225), 1F);
            using var fuente = new Font("Segoe UI", 8.2F, FontStyle.Regular);
            using var texto = new SolidBrush(Color.FromArgb(51, 65, 85));

            var rectCaja = new RectangleF(area.Left + 12, area.Top + 10, 358, 26);
            g.FillRectangle(fondo, rectCaja);
            g.DrawRectangle(borde, rectCaja.X, rectCaja.Y, rectCaja.Width, rectCaja.Height);

            DibujarItemLeyenda(g, area.Left + 22, area.Top + 18, Color.FromArgb(37, 99, 235), "Origen", fuente, texto);
            DibujarItemLeyenda(g, area.Left + 92, area.Top + 18, Color.FromArgb(220, 38, 38), "Destino", fuente, texto);
            DibujarItemLeyenda(g, area.Left + 168, area.Top + 18, Color.FromArgb(16, 145, 110), "Ruta optima", fuente, texto);
            DibujarItemLeyenda(g, area.Left + 274, area.Top + 18, Color.FromArgb(51, 65, 85), "Ciudad", fuente, texto);

            if (area.Width > 520)
            {
                using var pincelAyuda = new SolidBrush(Color.FromArgb(100, 116, 139));
                string ayuda = "Arrastra cualquier nodo para reacomodar";
                SizeF tamAyuda = g.MeasureString(ayuda, fuente);
                g.DrawString(ayuda, fuente, pincelAyuda, area.Right - tamAyuda.Width - 14F, area.Top + 15F);
            }
        }

        private static void DibujarItemLeyenda(Graphics g, float x, float y, Color color, string etiqueta, Font fuente, Brush texto)
        {
            using var b = new SolidBrush(color);
            g.FillEllipse(b, x, y, 10, 10);
            g.DrawString(etiqueta, fuente, texto, x + 14, y - 2);
        }

        public NodoGrafo? ObtenerNodoEnPunto(Rectangle area, GrafoPonderado grafo, Point punto)
        {
            if (area.Width < 40 || area.Height < 40 || grafo.Nodos.Count == 0)
            {
                return null;
            }

            int margenX = Math.Max(42, area.Width / 12);
            int margenSuperior = Math.Max(52, area.Height / 8);
            int margenInferior = Math.Max(44, area.Height / 9);
            int anchoUtil = Math.Max(1, area.Width - (margenX * 2));
            int altoUtil = Math.Max(1, area.Height - margenSuperior - margenInferior);
            int radio = Math.Clamp(Math.Min(area.Width, area.Height) / 22, 16, 25);

            foreach (NodoGrafo nodo in grafo.Nodos.Reverse())
            {
                float x = area.Left + margenX + (float)(nodo.PosX * anchoUtil);
                float y = area.Top + margenSuperior + (float)(nodo.PosY * altoUtil);
                float dx = punto.X - x;
                float dy = punto.Y - y;
                if ((dx * dx) + (dy * dy) <= (radio + 4) * (radio + 4))
                {
                    return nodo;
                }
            }

            return null;
        }

        public void ActualizarPosicionDesdePunto(Rectangle area, NodoGrafo nodo, Point punto)
        {
            if (area.Width < 40 || area.Height < 40)
            {
                return;
            }

            int margenX = Math.Max(42, area.Width / 12);
            int margenSuperior = Math.Max(52, area.Height / 8);
            int margenInferior = Math.Max(44, area.Height / 9);
            int anchoUtil = Math.Max(1, area.Width - (margenX * 2));
            int altoUtil = Math.Max(1, area.Height - margenSuperior - margenInferior);

            double normX = (punto.X - area.Left - margenX) / (double)anchoUtil;
            double normY = (punto.Y - area.Top - margenSuperior) / (double)altoUtil;

            nodo.PosX = Math.Clamp(normX, 0.04, 0.96);
            nodo.PosY = Math.Clamp(normY, 0.06, 0.94);
        }

        private static HashSet<(string, string)> ObtenerAristasEnRuta(ResultadoDijkstra? resultado)
        {
            var conjunto = new HashSet<(string, string)>();
            if (resultado == null || !resultado.ExisteRuta || resultado.RutaOptima.Count < 2)
            {
                return conjunto;
            }

            for (int i = 0; i < resultado.RutaOptima.Count - 1; i++)
            {
                string a = resultado.RutaOptima[i].ToUpperInvariant();
                string b = resultado.RutaOptima[i + 1].ToUpperInvariant();
                conjunto.Add((a, b));
                conjunto.Add((b, a));
            }

            return conjunto;
        }

        private static bool EsAristaOptima(AristaGrafo arista, HashSet<(string, string)> aristasOptimas)
        {
            string a = arista.Origen.Nombre.ToUpperInvariant();
            string b = arista.Destino.Nombre.ToUpperInvariant();
            return aristasOptimas.Contains((a, b));
        }

        private static (Color Fondo, Color Borde) ObtenerColoresNodo(string nombre, ResultadoDijkstra? resultado, HashSet<string> nodosOptimos)
        {
            if (resultado != null)
            {
                if (string.Equals(nombre, resultado.Origen, StringComparison.OrdinalIgnoreCase))
                {
                    return (Color.FromArgb(37, 99, 235), Color.FromArgb(191, 219, 254));
                }
                if (string.Equals(nombre, resultado.Destino, StringComparison.OrdinalIgnoreCase))
                {
                    return (Color.FromArgb(220, 38, 38), Color.FromArgb(254, 202, 202));
                }
            }

            if (nodosOptimos.Contains(nombre))
            {
                return (Color.FromArgb(16, 145, 110), Color.FromArgb(167, 243, 208));
            }

            return (Color.FromArgb(51, 65, 85), Color.White);
        }
    }
}
