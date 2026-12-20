using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GlebovLA.Sprint6.Task5.V18.Lib;

namespace Tyuiu.GlebovLA.Sprint6.Task5.V18.Test;

[TestClass]
public class DataServiceTest
{
    private readonly DataService ds = new DataService();

    [TestMethod]
    public void FractionalValuesInFileOrder()
    {
        string path = Path.GetTempFileName();
        try
        {
            string[] input =
            {
                "-17", "0", "12", "-14,32", "5",
                "-7,84", "12,89", "-1,57", "-3,64", "-13,26",
                "-8,91", "-17,77", "35", "-9", "13,83",
                "12,76", "8,86", "0", "-1,49", "-7"
            };
            File.WriteAllLines(path, input);

            double[] expected = { -14.32, -7.84, 12.89, -1.57, -3.64, -13.26,
                                  -8.91, -17.77, 13.83, 12.76, 8.86, -1.49 };
            CollectionAssert.AreEqual(expected, ds.LoadFromDataFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void RoundToThreePlaces()
    {
        string temp = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(temp, new[] { "1,2346", "", "-2.71828", "8" });
            CollectionAssert.AreEqual(new[] { 1.235, -2.718 }, ds.LoadFromDataFile(temp));
        }
        finally { File.Delete(temp); }
    }
}
