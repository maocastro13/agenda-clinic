using System;
using System.Drawing;

namespace AgendaClinic.WinForms.Presentation
{
    /// <summary>Palette and color conversions used by the client.</summary>
    public static class ColorHelper
    {
        /// <summary>Brand blue (#1E5AA8).</summary>
        public static readonly Color Blue = Color.FromArgb(30, 90, 168);

        /// <summary>Light blue used for selection and soft backgrounds.</summary>
        public static readonly Color LightBlue = Color.FromArgb(214, 228, 247);

        /// <summary>Gray for busy blocks of other clinics.</summary>
        public static readonly Color BusyGray = Color.FromArgb(150, 150, 150);

        /// <summary>Background of busy blocks.</summary>
        public static readonly Color BusyBackground = Color.FromArgb(236, 236, 236);

        /// <summary>Red for conflicts and errors.</summary>
        public static readonly Color ErrorRed = Color.FromArgb(192, 32, 38);

        /// <summary>Soft red background for error panels.</summary>
        public static readonly Color ErrorBackground = Color.FromArgb(253, 236, 236);

        /// <summary>Converts "#RRGGBB" to a color; returns the brand blue when invalid.</summary>
        /// <param name="hex">Hexadecimal color.</param>
        public static Color FromHex(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
            {
                return Blue;
            }

            try
            {
                return ColorTranslator.FromHtml(hex.Trim());
            }
            catch (Exception)
            {
                return Blue;
            }
        }
    }
}
