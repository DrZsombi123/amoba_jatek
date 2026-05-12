using System;
using System.Windows;

namespace Amoba
{
    public class Program
    {
        [STAThread]
        public static void Main()
        {
            Application alkalmazas = new Application();
            alkalmazas.Run(new MainWindow());
        }
    }
}
