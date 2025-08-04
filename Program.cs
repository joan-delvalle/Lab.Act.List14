using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> countries = new List<string>
        {
            "Philippines", "Japan", "France", "Canada", "Brazil"
        };

                List<string> capitals = new List<string>
        {
            "Manila", "Tokyo", "Paris", "Ottawa", "Brasília"
        };

                Console.Write("Enter a country name: ");
                string inputCountry = Console.ReadLine().ToLower();

                bool found = false;

                for (int i = 0; i < countries.Count; i++)
                {
                    if (countries[i].ToLower() == inputCountry)
                    {
                        Console.WriteLine($"The capital of {countries[i]} is {capitals[i]}.");
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Country not found.");
                }
            
        }

    }
}

