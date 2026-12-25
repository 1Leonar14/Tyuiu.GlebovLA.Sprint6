using System;
using System.Windows.Forms;

namespace Tyuiu.GlebovLA.Sprint6.Task6.V20;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
