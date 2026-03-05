using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2.feladat01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int SorokSzama = File.ReadAllLines("gyumolcs.txt").Length;

            Console.WriteLine("SorokSzama: " + SorokSzama);

            Console.ReadKey();
        }
    }
}
