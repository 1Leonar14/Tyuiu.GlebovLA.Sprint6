using System;
using System.Windows.Forms;

namespace Tyuiu.GlebovLA.Sprint6.Task0.V25
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new FormMain());
        }
    }
}