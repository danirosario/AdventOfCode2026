using System;
using System.IO;
using System.Collections.Generic;

namespace Ex_01_Parte_02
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
            
            System.Console.WriteLine("ID Counts:");
            foreach (var idQuantity in idCount)
            {
                System.Console.WriteLine($"ID: {idQuantity.Key} | Count: {idQuantity.Value}");
            }

            var orderedIdCount = idCount.OrderBy(x => x.Value).ToList();

            System.Console.WriteLine("Ordered ID Counts:");
            foreach (var idQuantity in orderedIdCount)
            {
                System.Console.WriteLine($"ID: {idQuantity.Key} | Count: {idQuantity.Value}");
            }

            var leastOften3Ids = orderedIdCount.Take(3).ToList();
            var multiplication3LeastOftenIds = 1;

            System.Console.WriteLine("Top 3 IDs:");
            foreach (var idQuantity in leastOften3Ids)
            {
                System.Console.WriteLine($"ID: {idQuantity.Key} | Count: {idQuantity.Value}");
                multiplication3LeastOftenIds *= idQuantity.Key;
            }

            System.Console.WriteLine($"Multiplication of the 3 least often IDs: {multiplication3LeastOftenIds}");

            reader.Close();
        }
    }
}
