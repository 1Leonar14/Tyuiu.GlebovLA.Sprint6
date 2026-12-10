using System;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GlebovLA.Sprint6.Task1.V1.Lib
{
    public class DataService : ISprint6Task1V1
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[stopValue - startValue + 1];
            for (int i = 0; i < res.Length; i++)
            {
                double x = (double)startValue + i;
                if (x + 2.5 == 0)
                    res[i] = 0;
                else
                    res[i] = Math.Round(Math.Cos(2 * x) + Math.Sin(x) / (x + 2.5) + 2 * x, 2);
            }
            return res;
        }
    }
}
