using System;
using System.IO;
using System.Collections.Generic;

namespace Ex_01
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = Path.Combine("Exercicio01", "Ex_01_input", "input.txt");
            StreamReader reader = new StreamReader(path);
            string line;
            int id;

            Dictionary<int, int> idCount = new Dictionary<int, int>();

            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split('\n');
                id = int.Parse(parts[0]);

                if (idCount.ContainsKey(id))
                {
                    idCount[id]++;
                }
                else
                {
                    idCount[id] = 1;
                }
            }

            var orderedIdCount = idCount.OrderByDescending(x => x.Value).ToList();
            var top3Ids = orderedIdCount.Take(3).ToList();
            var multiplication3MostCommonIds = 1;

            System.Console.WriteLine("Top 3 IDs:");
            foreach (var idQuantity in top3Ids)
            {
                System.Console.WriteLine($"ID: {idQuantity.Key} | Count: {idQuantity.Value}");
                multiplication3MostCommonIds *= idQuantity.Key;
            }

            System.Console.WriteLine($"Multiplication of the 3 most common IDs: {multiplication3MostCommonIds}");

            reader.Close();
        }
    }
}
