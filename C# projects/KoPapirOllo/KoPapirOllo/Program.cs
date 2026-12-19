using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoPapirOllo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kő Papír Olló");
            Console.WriteLine(" Kérlek válassz: Kő=1 Papír=2 Olló=3");
            int jatekos=int.Parse(Console.ReadLine());
           Random rnd=new Random();
            int comp = rnd.Next(1,3);
            if ((jatekos==1 && comp==3) ||(jatekos==2 && comp==1)||(jatekos==3 && comp==2))
            {
                Console.WriteLine("Nyertél!");
            }
            else if((comp==1 && jatekos==3) || (comp==2 && jatekos==1)||(comp==3 && jatekos==2))

            {
                Console.WriteLine("Vesztettél");
            }
            else if (jatekos==comp)
            {
                Console.WriteLine("Döntetlen");
            }
            Console.ReadKey();
        }
    }
}
