using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace AgendaClinic.WinForms.Presentation
{
    /// <summary>Draws a simple clinic logo: a rounded square in the clinic color with its initials.</summary>
    public static class LogoFactory
    {
        /// <summary>Draws the logo.</summary>
        /// <param name="text">Initials, e.g. "AC".</param>
        /// <param name="color">Fill color.</param>
        /// <param name="size">Side in pixels.</param>
        public static Bitmap Create(string text, Color color, int size)
        {
            var bitmap = new Bitmap(size, size);
            int radius = size / 4;
            int d = radius * 2;
            using (Graphics g = Graphics.FromImage(bitmap))
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            using (var pen = new Pen(Color.White, 2F))
            using (var font = new Font("Segoe UI", size / 2.6F, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                int s = size - 2;
                path.AddArc(1, 1, d, d, 180, 90);
                path.AddArc(s - d, 1, d, d, 270, 90);
                path.AddArc(s - d, s - d, d, d, 0, 90);
                path.AddArc(1, s - d, d, d, 90, 90);
                path.CloseFigure();
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
                g.DrawString(text, font, Brushes.White, new RectangleF(0, 0, size, size), format);
            }

            return bitmap;
        }

        /// <summary>Initials of a clinic name, ignoring the word "Sede" (e.g. "Sede Chicó" gives "C").</summary>
        public static string InitialsOf(string clinicName)
        {
            string result = string.Empty;
            foreach (string part in (clinicName ?? string.Empty).Split(' '))
            {
                if (part.Length > 0 && !string.Equals(part, "Sede", System.StringComparison.OrdinalIgnoreCase))
                {
                    result += char.ToUpperInvariant(part[0]);
                }
            }

            return result.Length == 0 ? "AC" : (result.Length > 2 ? result.Substring(0, 2) : result);
        }
    }
}
