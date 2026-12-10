using System;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GlebovLA.Sprint6.Task2.V27.Lib;
public class DataService : ISprint6Task2V27
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        double[] result = new double[stopValue - startValue + 1];
        for (int i = 0; i < result.Length; i++)
        {
            double x = (double)startValue + i;
            double denominator = Math.Cos(x) - 2 * x;
            result[i] = denominator == 0 ? 0 : Math.Round((2 * x - 3) / denominator + 5 * x - Math.Sin(x), 2);
        }
        return result;
    }
}
