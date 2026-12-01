using ADvent2026.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADvent2026.Opdrachten;

public class Opdracht1_1 : IOpdracht
{
    public void Run()
    {
        StreamReader sr = new StreamReader("..\\..\\..\\Resources\\O1.txt");
        Dictionary<int, int> productManifesto = new Dictionary<int, int>();
        string line = sr.ReadLine();

        while(line != string.Empty && line != null)
        {
            int parsedLine = int.Parse(line);
            if (productManifesto.ContainsKey(parsedLine))
            {
                productManifesto[parsedLine]++;
            }
            else
            {
                productManifesto.Add(parsedLine, 1);
            }

            line = sr.ReadLine();
        }

        int[,] topThree = new int[3,2];
        foreach(KeyValuePair<int, int> item in productManifesto)
        {
            //BumpTopThree(item, topThree);
            BumpBottomThree(item, topThree);
        }

        Console.WriteLine($"{topThree[0, 0]}, {topThree[1, 0]}, {topThree[2, 0]}");
        Console.WriteLine($"{topThree[0, 0] * topThree[1, 0] * topThree[2, 0]}");
    }

    private void BumpTopThree(KeyValuePair<int, int> item, int[,] topThree)
    {
        if (topThree[0,1] < item.Value)
        {
            topThree[2, 0] = topThree[1, 0];
            topThree[2, 1] = topThree[1, 1];
            topThree[1, 0] = topThree[0, 0];
            topThree[1, 1] = topThree[0, 1];
            topThree[0, 0] = item.Key;
            topThree[0,1] = item.Value;
        }
        else if (topThree[1,1] < item.Value)
        {
            topThree[2, 0] = topThree[1, 0];
            topThree[2, 1] = topThree[1, 1];
            topThree[1, 0] = item.Key;
            topThree[1, 1] = item.Value;
        }
        else if (topThree[2,1] < item.Value)
        {
            topThree[2, 0] = item.Key;
            topThree[2, 1] = item.Value;
        }
    }

    private void BumpBottomThree(KeyValuePair<int, int> item, int[,] topThree)
    {
        if (topThree[0, 1] > item.Value || topThree[0,1] == 0)
        {
            topThree[2, 0] = topThree[1, 0];
            topThree[2, 1] = topThree[1, 1];
            topThree[1, 0] = topThree[0, 0];
            topThree[1, 1] = topThree[0, 1];
            topThree[0, 0] = item.Key;
            topThree[0, 1] = item.Value;
        }
        else if (topThree[1, 1] > item.Value || topThree[1, 1] == 0)
        {
            topThree[2, 0] = topThree[1, 0];
            topThree[2, 1] = topThree[1, 1];
            topThree[1, 0] = item.Key;
            topThree[1, 1] = item.Value;
        }
        else if (topThree[2, 1] > item.Value || topThree[2, 1] == 0)
        {
            topThree[2, 0] = item.Key;
            topThree[2, 1] = item.Value;
        }
    }
}
