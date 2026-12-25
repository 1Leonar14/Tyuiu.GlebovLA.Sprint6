using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GlebovLA.Sprint6.Task7.V28.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GlebovLA.Sprint6.Task7.V28.Test;

[TestClass]
public class DataServiceTest
{
    private readonly ISprint6Task7V28 ds = new DataService();
    private readonly string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private string InputPath => Path.Combine(folder, "InPutFileTask7V28.csv");

    [TestInitialize]
    public void CreateFolder()
    {
        Directory.CreateDirectory(folder);
    }

    [TestCleanup]
    public void DeleteFolder()
    {
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    [TestMethod]
    public void ValidGetMatrix()
    {
        string[] lines = { "1;2;3;4", "4;5;6;7", "7;8;9;10", "10;11;12;13",
                           "5;6;7;8", "3;4;5;6", "13;-7;14;13", "9;10;11;12" };
        File.WriteAllLines(InputPath, lines);
        int[,] expected = {
            { 1, 2, 3, 4 }, { 4, 5, 6, 7 }, { 7, 8, 9, 10 }, { 10, 11, 12, 13 },
            { 5, 6, 7, 8 }, { 3, 4, 5, 6 }, { 13, 0, 0, 13 }, { 9, 10, 11, 12 }
        };

        int[,] actual = ds.GetMatrix(InputPath);
        AssertMatrix(expected, actual);
        CollectionAssert.AreEqual(lines, File.ReadAllLines(InputPath));
    }

    [DataTestMethod]
    [DataRow("13;13;13", "13;13;13")]
    [DataRow("0;-13;113", "0;0;0")]
    [DataRow("1;13;-2147483648", "0;13;0")]
    [DataRow("13", "13")]
    [DataRow("-8", "0")]
    public void SeventhRowOnly(string row, string expected)
    {
        File.WriteAllLines(InputPath, Enumerable.Repeat(row, 7));
        int[,] actual = ds.GetMatrix(InputPath);
        Assert.AreEqual(7, actual.GetLength(0));
        int[] values = expected.Split(';').Select(int.Parse).ToArray();
        Assert.AreEqual(values.Length, actual.GetLength(1));
        for (int j = 0; j < values.Length; j++)
            Assert.AreEqual(values[j], actual[6, j]);
    }

    [TestMethod]
    public void ShortMatrixRemainsUnchanged()
    {
        File.WriteAllText(InputPath, "7;8;9\n13;-5;1");
        AssertMatrix(new int[,] { { 7, 8, 9 }, { 13, -5, 1 } }, ds.GetMatrix(InputPath));
    }

    [DataTestMethod]
    [DataRow(';')]
    [DataRow(',')]
    public void ReadAndProcessBothSeparators(char separator)
    {
        string line = $" -8 {separator}13{separator} 12";
        File.WriteAllLines(InputPath, Enumerable.Repeat(line, 8));
        int[,] input = DataService.LoadFromFileData(InputPath, out char actual);
        int[,] result = ds.GetMatrix(InputPath);

        Assert.AreEqual(separator, actual);
        Assert.AreEqual(-8, input[6, 0]);
        Assert.AreEqual(0, result[6, 0]);
        Assert.AreEqual(13, result[6, 1]);
        Assert.AreEqual(0, result[6, 2]);
        Assert.AreEqual(12, result[7, 2]);
    }

    [TestMethod]
    public void OriginalMatrixIsNotOverwritten()
    {
        File.WriteAllLines(InputPath, Enumerable.Repeat("8;13", 7));
        byte[] original = File.ReadAllBytes(InputPath);
        int[,] result = ds.GetMatrix(InputPath);
        Assert.AreEqual(0, result[6, 0]);
        CollectionAssert.AreEqual(original, File.ReadAllBytes(InputPath));
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("1;2\n3")]
    [DataRow("4;abc")]
    [DataRow("1;;2")]
    [DataRow("2147483648;1")]
    public void BadCsvIsRejected(string content)
    {
        File.WriteAllText(InputPath, content);
        Assert.ThrowsException<FormatException>(() => ds.GetMatrix(InputPath));
    }

    [TestMethod]
    public void MissingInputFile()
    {
        Assert.ThrowsException<FileNotFoundException>(() => ds.GetMatrix(InputPath));
    }

    private static void AssertMatrix(int[,] expected, int[,] actual)
    {
        Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
        Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));
        CollectionAssert.AreEqual(expected.Cast<int>().ToArray(), actual.Cast<int>().ToArray());
    }
}
