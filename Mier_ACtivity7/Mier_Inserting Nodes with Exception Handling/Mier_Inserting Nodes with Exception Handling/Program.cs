using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mier_Inserting_Nodes_with_Exception_Handling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<string> anyClassmates = new LinkedList<string>();
            int numberOfClassmates = 0;

            Console.Clear();

            //Execption handling for number of classmates
            while (true)
            {
                try
                {
                    Console.Write("How many classmates would you like to name (5-10)? ");
                    numberOfClassmates = int.Parse(Console.ReadLine());

                    if (numberOfClassmates < 5 || numberOfClassmates > 10)
                    {
                        Console.WriteLine("You must enter between 5 and 10 names.\n");
                        continue;
                    }
                    break;
                }
                catch 
                {
                    Console.WriteLine("Invalid input.Please enter a number.\n");
                }
                
            }
            Console.WriteLine("Enter the names of your classmates:\n");
            for (int i = 0; i < numberOfClassmates; i++)
            {
                Console.Write("Classmate{0}: ", i + 1);
                string classmateName = Console.ReadLine();
                anyClassmates.AddLast(classmateName);
            }
            //Convert LL to Array
            string[] namesArray = new string[anyClassmates.Count];
            anyClassmates.CopyTo(namesArray, 0);

            //Sort the Array
            Array.Sort(namesArray);

            //Clear LL and add sorted value
            anyClassmates.Clear();
            foreach (string name in namesArray)
            {
                anyClassmates.AddLast(name);
            }

            //Display stored LL
            Console.Clear();
            Console.WriteLine("You sorted classmates name are:\n");
            foreach (string classmates in anyClassmates)
            {
                Console.Write(classmates + " - > ");
            }
            Console.WriteLine("null");
            Console.ReadKey();


        }
    }
}
