using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.IO;
using System.Threading;

namespace WritingToAFile_MasonSeale
{
    internal class Program
    {
        static Random rng = new Random();
        static int points;
        static string name;
        static void Main(string[] args)
        {
            Console.WriteLine("Generating score");
            points = rng.Next(1, 1000);
            Console.WriteLine(points);
            Thread.Sleep(1000);
            entername();
            Console.WriteLine("Press any key to end the game.");
            Console.ReadKey();
        }
        static void entername()
        {
            while (true)
            {
                Console.WriteLine("Please Enter 3 characters");
                name = Console.ReadLine();
                if(name.Length != 3)
                {
                    continue;
                }
                else
                {
                    

                    string alltogethernow = $"{points} {name},";
                    string path = @"data.txt";
                    string data = File.ReadAllText(path);
                    string pain = alltogethernow + data;
                    File.WriteAllText(path, pain);
                    string[] thing = pain.Split(',');
                    Array.Sort(thing);
                    Array.Reverse(thing);
                    for (int i = 0; i < thing.Length; i++)
                    {
                        Console.WriteLine(thing[i]);
                    }
                    return;

                }
            }

        }
            
    }
}
