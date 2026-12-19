using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography;

namespace Ex_02
{
    public class Program
    {
        Dictionary<char, int> colors = new Dictionary<char, int>()
        {
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5}
        };

        public static void Main(string[] args)
        {
            Program program = new Program();

            string path = "Ex_02_Input/input.txt";
            string input = File.ReadAllText(path).Trim();
            int totalDistance = 0;

            char from = 'r';
            for (int i = 0; i < input.Length; i++)
            {
                char to = input[i];
                totalDistance += program.GetDistance(from, to);
                from = to;
            }
            Console.WriteLine($"Total distance: {totalDistance}");
        }

        public int GetDistance(char from, char to)
        {
            int fromValue = colors[from];
            int toValue   = colors[to];
            int result;

            if (toValue < fromValue)
            {
                result = toValue - fromValue + 6;
            }
            else if (toValue == fromValue)
            {
                result = 6;
            }
            else
            {
                result = toValue - fromValue;
            }
            return result;
        }
    }
}