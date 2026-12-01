using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace AgendaClinic.WinForms.Presentation
{
    /// <summary>Draws circular initials avatars for doctors (photos are not served by the API).</summary>
    public static class AvatarFactory
    {
        private static readonly Color[] Palette =
        {
            Color.FromArgb(30, 90, 168),
            Color.FromArgb(0, 121, 107),
            Color.FromArgb(94, 53, 177),
            Color.FromArgb(198, 40, 40),
            Color.FromArgb(239, 108, 0),
        };

        /// <summary>Initials of a name, skipping titles such as "Dr.".</summary>
        public static string GetInitials(string name)
        {
            string initials = string.Empty;
            foreach (string part in (name ?? string.Empty).Split(' '))
            {
                if (part.Length == 0 || part.EndsWith(".", System.StringComparison.Ordinal))
                {
                    continue;
                }

                initials += char.ToUpperInvariant(part[0]);
                if (initials.Length == 2)
                {
                    break;
                }
            }

            return initials.Length == 0 ? "?" : initials;
        }

        /// <summary>Picks a stable palette color for a name.</summary>
        public static Color ColorFor(string name)
        {
            int hash = 0;
            foreach (char c in name ?? string.Empty)
            {
                hash = (hash * 31 + c) & 0x7fffffff;
            }

            return Palette[hash % Palette.Length];
        }

        /// <summary>Draws the avatar.</summary>
        /// <param name="name">Doctor name.</param>
        /// <param name="size">Side in pixels.</param>
        public static Bitmap Create(string name, int size)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bitmap))
            using (var brush = new SolidBrush(ColorFor(name)))
            using (var font = new Font("Segoe UI", size / 3.2F, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.FillEllipse(brush, 0, 0, size - 1, size - 1);
                g.DrawString(GetInitials(name), font, Brushes.White, new RectangleF(0, 0, size, size), format);
            }

            return bitmap;
        }
    }
}
