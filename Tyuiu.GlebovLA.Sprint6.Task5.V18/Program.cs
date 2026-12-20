namespace Tyuiu.GlebovLA.Sprint6.Task5.V18;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
