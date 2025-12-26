using System;
using System.Windows.Forms;

namespace KutuphaneSistemi
{
    static class Program
    {
        /// <summary>
        /// Uygulamanýn ana girdi noktasý.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Burasý çok önemli: Form1'i baþlat diyoruz.
            Application.Run(new Form1());
        }
    }
}