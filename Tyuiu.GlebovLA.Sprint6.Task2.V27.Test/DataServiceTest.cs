using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GlebovLA.Sprint6.Task2.V27.Lib;
namespace Tyuiu.GlebovLA.Sprint6.Task2.V27.Test;
[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckGetMassFunction()
    {
        DataService ds = new DataService();
        double[] wait = { -27.22, -22.25, -16.66, -11.04, -6.13, -3.00, 4.84, 8.86, 14.43, 20.18, 25.24 };
        CollectionAssert.AreEqual(wait, ds.GetMassFunction(-5, 5));
    }
}
