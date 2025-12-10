using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            UserStore.LoadFromFile();
            Application.Run(new LoginForm());
        }
    }
}