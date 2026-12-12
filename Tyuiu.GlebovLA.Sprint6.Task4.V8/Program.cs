namespace Tyuiu.GlebovLA.Sprint6.Task4.V8;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
