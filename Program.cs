using System;
using System.Windows.Forms;
using NetMirrorWinForms.Views;

namespace NetMirrorWinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Now starting with LoginForm (from fellow module)
            Application.Run(new LoginForm());
        }
    }
}
