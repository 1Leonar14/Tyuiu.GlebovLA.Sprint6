using System;
using System.Collections.Generic;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GlebovLA.Sprint6.Task6.V20.Lib;

public class DataService : ISprint6Task6V20
{
    public string CollectTextFromFile(string path)
    {
        List<string> result = new List<string>();

        foreach (string line in File.ReadLines(path))
        {
            string[] words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length >= 2)
            {
                result.Add(words[1]);
            }
        }

        return string.Join(" ", result);
    }
}
