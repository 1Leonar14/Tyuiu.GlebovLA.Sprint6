using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GlebovLA.Sprint6.Task4.V8.Lib;
namespace Tyuiu.GlebovLA.Sprint6.Task4.V8.Test;
[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckMassFunction()
    {
        double[] expected = { -8.86, -7.19, -6.14, -4.76, -2.33, 1.0, 4.38, 0, 6.13, 7.07, 8.61 };
        CollectionAssert.AreEqual(expected, new DataService().GetMassFunction(-5, 5));
    }
    [TestMethod]
    public void CheckDivisionByZero() => Assert.AreEqual(0.0, new DataService().GetMassFunction(2, 2)[0]);
}
