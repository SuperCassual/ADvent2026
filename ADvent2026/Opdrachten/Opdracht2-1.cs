using ADvent2026.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ADvent2026.Opdrachten;

public class Opdracht2_1 : IOpdracht
{
    public void Run()
    {
        StreamReader sr = new StreamReader("..\\..\\..\\Resources\\O2.txt");
        int totalDistance = 0;
        char currentChar = 'r';
        Dictionary<char, int> lookUpTable = CreateLookupTable();
        string sequence = sr.ReadLine();

        FumbleSequence(sequence);

        while(sequence != string.Empty)
        {
            char nextChar = sequence.Substring(0, 1).ToCharArray()[0];
            totalDistance += EnsurePositive(lookUpTable[nextChar] - lookUpTable[currentChar]);
            currentChar = nextChar;
            sequence = sequence.Substring(1);
        }
        Console.WriteLine($"Normal distance is: {totalDistance}");

    }

    private int EnsurePositive(int value)
    {
        while(value < 1)
        {
            value += 6;
        }
        return value;
    }

    private Dictionary<char, int> CreateLookupTable()
    {
        Dictionary<char, int> lookupTable = new Dictionary<char, int>();
        lookupTable.Add('r', 0);
        lookupTable.Add('o', 1);
        lookupTable.Add('y', 2);
        lookupTable.Add('g', 3);
        lookupTable.Add('b', 4);
        lookupTable.Add('v', 5);
        return lookupTable;
    }

    private void FumbleSequence(string sequence)
    {
        Console.WriteLine($"Max distance is: {sequence.Length * 6 - 5}");
    }
}


