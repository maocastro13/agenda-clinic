using System;
using System.Windows.Forms;

namespace AgendaClinic.WinForms
{
    /// <summary>Entry point of the AgendaClinic desktop client.</summary>
    internal static class Program
    {
        /// <summary>Starts the Windows Forms message loop with the main form.</summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
