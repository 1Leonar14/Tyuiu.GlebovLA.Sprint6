using System;
using System.IO;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GlebovLA.Sprint6.Task7.V28.Lib;

public class DataService : ISprint6Task7V28
{
    public int[,] GetMatrix(string path)
    {
        int[,] matrix = LoadFromFileData(path, out _);

        if (matrix.GetLength(0) >= 7)
        {
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                if (matrix[6, column] != 13)
                {
                    matrix[6, column] = 0;
                }
            }
        }

        return matrix;
    }

    public static int[,] LoadFromFileData(string path, out char separator)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
        {
            throw new FormatException("Файл пуст или первая строка не содержит чисел.");
        }

        separator = lines[0].Contains(',') && !lines[0].Contains(';') ? ',' : ';';
        int rows = lines.Length;
        int columns = lines[0].Split(separator).Length;
        int[,] matrix = new int[rows, columns];

        for (int i = 0; i < rows; i++)
        {
            string[] cells = lines[i].Split(separator, StringSplitOptions.TrimEntries);
            if (cells.Length != columns)
            {
                throw new FormatException($"Строка {i + 1}: ожидалось {columns} значений, получено {cells.Length}.");
            }

            for (int j = 0; j < columns; j++)
            {
                if (!int.TryParse(cells[j], NumberStyles.Integer, CultureInfo.InvariantCulture, out matrix[i, j]))
                {
                    throw new FormatException($"Строка {i + 1}, столбец {j + 1}: ожидалось целое число.");
                }
            }
        }

        return matrix;
    }
}
