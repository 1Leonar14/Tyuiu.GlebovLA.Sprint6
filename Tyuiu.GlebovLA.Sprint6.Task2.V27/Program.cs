namespace Tyuiu.GlebovLA.Sprint6.Task2.V27;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
