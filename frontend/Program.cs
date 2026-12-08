using System;
using System.Windows.Forms;

namespace GamingStore.Frontend
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Repositories use relative text-file paths. Anchor them beside this
            // executable so Visual Studio's launch directory cannot hide the data.
            Environment.CurrentDirectory = Application.StartupPath;

            StoreContext context = new StoreContext();
            Application.Run(new MainForm(context));
        }
    }
}
