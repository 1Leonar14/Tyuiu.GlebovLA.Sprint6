using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GlebovLA.Sprint6.Task3.V2.Lib;
public class DataService : ISprint6Task3V2
{
    public int[,] Calculate(int[,] matrix)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (matrix[0, j] % 2 == 0) matrix[0, j] = 0;
        }
        return matrix;
    }
}
