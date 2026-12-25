using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GlebovLA.Sprint6.Task6.V20.Lib;

namespace Tyuiu.GlebovLA.Sprint6.Task6.V20.Test;

[TestClass]
public class DataServiceTest
{
    [DataTestMethod]
    [DataRow("Сегодня читаем рассказ.\nНовый текст уже готов.\nБерём из списка книгу.\nКопия файла сохранена.", "читаем текст из файла")]
    [DataRow("   раз   два   три\r\nодин\tчетыре", "два четыре")]
    [DataRow("слово\n\nА Б В\n   \nГ Д", "Б Д")]
    [DataRow("первое второе", "второе")]
    [DataRow("раз два\nтри два\nпять шесть!", "два два шесть!")]
    [DataRow("\n  \nслово", "")]
    [DataRow("", "")]
    public void ValidCollectTextFromFile(string input, string expected)
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, input);
            DataService ds = new DataService();
            string actual = ds.CollectTextFromFile(path);
            Assert.AreEqual(expected, actual);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void MissingFileThrowsFileNotFoundException()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".txt");
        DataService ds = new DataService();

        Assert.ThrowsException<FileNotFoundException>(() => ds.CollectTextFromFile(path));
    }
}
