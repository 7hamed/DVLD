using PresentationLayer.People;
using PresentationLayer.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PresentationLayer.Login;
using BusinessLogicLayer.Classes;

namespace PresentationLayer
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            do
            {
                Application.Run(new frmLogin());

                if (clsGlobal.CurrentUser != null)
                    Application.Run(new frmMainScreen());

            } while (clsGlobal.CurrentUser == null);

        }
    }
}
