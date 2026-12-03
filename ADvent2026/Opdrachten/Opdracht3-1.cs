using ADvent2026.Classes;
using ADvent2026.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace ADvent2026.Opdrachten;

//143 is too low
public class Opdracht3_1 : IOpdracht
{
    List<int>[] _treeRows;
    public void Run()
    {
        SetupForest();
        CalculateTreeSquares();
        GetRotatedIdiot();
    }

    private void SetupForest()
    {
        _treeRows = new List<int>[141];
        StreamReader sr = new StreamReader("..\\..\\..\\Resources\\O3.txt");
        string line = sr.ReadLine();
        for (int y = 0; line != string.Empty && line != null; y++, line = sr.ReadLine())
        {
            List<int> trees = new List<int>();
            for (int x = 0; x < _treeRows.Length; x++)
            {
                string spot = line.Substring(x, 1);
                if (spot == "#")
                {
                    trees.Add(x);
                }
            }
            _treeRows[y] = trees;
        }
    }

    private void CalculateTreeSquares()
    {
        int result = 0;
        for(int y = 0, length = _treeRows.Length; y < length - 1; y++)
        {
            for(int x = 0, count = _treeRows[y].Count; x < count - 1; x++)
            {
                for(int pivot = x + 1; pivot < count; pivot++)
                {
                    int side = _treeRows[y][pivot] - _treeRows[y][x];
                    if (y + side >= length)
                        continue;
                    if (_treeRows[y + side].Contains(_treeRows[y][x]) && _treeRows[y + side].Contains(_treeRows[y][pivot]))
                        result++;
                }
                
            }
        }
        Console.WriteLine(result);
    }

    private void GetRotatedIdiot()
    {
        int result = 0;
        for (int y = 0, length = _treeRows.Length; y < length - 1; y++)
        {
            for (int entry = 0, count = _treeRows[y].Count; entry < count; entry++)
            {
                result += FindCorners(_treeRows[y][entry], y);
            }
        }

        Console.WriteLine(result);
    }

    private int FindCorners(int x, int y)
    {
        int rotatedResult = 0;
        for(int yPivot = y, length = _treeRows.Length; yPivot < length; yPivot++)
        {
            foreach(int xValue in _treeRows[yPivot])
            {
                if (xValue <= x)
                    continue;
                Int2 firstCoordinate = new Int2(x, y);
                Int2 nextNeighbour = new Int2(xValue, yPivot);
                Int2 distanceVector = new Int2(xValue - x, yPivot - y);

                distanceVector.Rotate90();
                Int2 possibleThird = nextNeighbour + distanceVector;
                if(possibleThird.Y < 0 || possibleThird.Y >= length)
                {
                    continue;
                }
                if (!_treeRows[possibleThird.Y].Contains(possibleThird.X))
                {
                    continue;
                }

                distanceVector.Rotate90();
                Int2 possibleFourth = possibleThird + distanceVector;
                if(possibleFourth.Y < 0 || possibleFourth.Y >= length)
                {
                    continue;
                }
                if (_treeRows[possibleFourth.Y].Contains(possibleFourth.X))
                {
                    rotatedResult++;
                }
            }
        }

        return rotatedResult;
    }
}
