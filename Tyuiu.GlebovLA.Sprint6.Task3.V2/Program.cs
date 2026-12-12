namespace Tyuiu.GlebovLA.Sprint6.Task3.V2;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
