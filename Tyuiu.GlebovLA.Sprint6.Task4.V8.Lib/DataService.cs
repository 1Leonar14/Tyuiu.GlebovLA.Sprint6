using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GlebovLA.Sprint6.Task4.V8.Lib;
public class DataService : ISprint6Task4V8
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        double[] result = new double[stopValue - startValue + 1];
        for (int x = startValue; x <= stopValue; x++)
        {
            double denominator = 2.0 - x;
            result[x - startValue] = denominator == 0 ? 0 : Math.Round(Math.Sin(x) + (Math.Cos(x) + 1) / denominator + 2.0 * x, 2);
        }
        return result;
    }
}
