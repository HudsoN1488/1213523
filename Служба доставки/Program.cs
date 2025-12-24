using System;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    static class Program
    {
        public static DataManager DB = new DataManager();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}