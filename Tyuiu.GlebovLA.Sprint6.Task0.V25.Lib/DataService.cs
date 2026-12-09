using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GlebovLA.Sprint6.Task0.V25.Lib
{
    public class DataService : ISprint6Task0V25
    {
        public double Calculate(int x)
        {
            double res = x / Math.Sqrt(x * x + x);
            return Math.Round(res, 3);
        }
    }
}