using System;
using System.Windows.Forms;

namespace StreamingVentas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm()); // ← arranca con el Login
        }
    }
}
