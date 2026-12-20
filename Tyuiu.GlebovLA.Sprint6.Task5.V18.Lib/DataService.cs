using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GlebovLA.Sprint6.Task5.V18.Lib;

public class DataService : ISprint6Task5V18
{
    public double[] LoadFromDataFile(string path)
    {
        List<double> result = new List<double>();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) continue;
            string text = line.Trim().Replace(',', '.');
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                || !double.IsFinite(value))
                throw new FormatException($"Строка {lineNumber} содержит некорректное число.");

            if (value != Math.Truncate(value))
                result.Add(Math.Round(value, 3));
        }
        return result.ToArray();
    }
}
