using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gondoltam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Gondoltam egy számra
            //Számítógép gondol egy random számra
            //változó, Random
            Random rnd = new Random();
            bool gondoltam = true;
            while (gondoltam)
            {
                int comp = rnd.Next(1, 100);
                //Játékosnak ki kell találnia ezt a számot
                Console.WriteLine("Mondj egy számot 1 és 100 között");
                //változó, konvertálás
                int jatekos = int.Parse(Console.ReadLine());

                //találgatás
                //while-->amíg a feltétel igaz
                // 7 élet
                int elet = 7;
                while (comp != jatekos && elet > 0)
                {
                    if (comp > jatekos)
                    {
                        Console.WriteLine("Nagyobb számra gondoltam");
                    }
                    else
                    {
                        Console.WriteLine("Kisebb számra gondoltam");
                    }
                    elet--;
                    jatekos = int.Parse(Console.ReadLine());
                }
                if (elet > 0)
                {
                    Console.WriteLine("Gratulálunk eltaláltad!");
                }
                else
                {
                    Console.WriteLine("Sajnos vesztettél");
                }
                Console.WriteLine("Akarsz még játszani? I/N");
                string valasz= Console.ReadLine();
                if ( valasz=="N")
                {
                    gondoltam = false;
                }
            }
                Console.ReadKey();
        }
    }
}
