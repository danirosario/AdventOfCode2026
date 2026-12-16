using System;
using System.IO;

namespace Ex_01
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = Path.Combine("Exercicio01", "Ex_01_input", "input.txt");
            StreamReader reader = new StreamReader(path);
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
            reader.Close();
        }
    }
}
