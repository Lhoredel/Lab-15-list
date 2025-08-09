using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_15_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> courses = new List<string>();

            while (courses.Count < 6)
            {
                Console.Write("Enter course code (5 chars): ");
                string code = Console.ReadLine();

                if (code.Length != 5)
                {
                    Console.WriteLine("Invalid length.");
                }
                else if (courses.Contains(code))
                {
                    Console.WriteLine("Duplicate course.");
                }
                else
                {
                    courses.Add(code);
                    Console.WriteLine("Course added.");
                }
            }

            Console.WriteLine("Registered Courses:");
            foreach (string c in courses)
                Console.WriteLine(c);
        }
    }
}

