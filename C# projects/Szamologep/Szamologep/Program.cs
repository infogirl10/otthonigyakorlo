using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Szamologep
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kérlek adj meg egy műveletet! osztás=/, szorzás=*, összeadás=+, kivonás=-");
            string muvelet = Console.ReadLine();
            Console.WriteLine("Első érték:");
            int elso = int.Parse(Console.ReadLine());
            Console.WriteLine("Második érték:");
            int masodik = int.Parse(Console.ReadLine());

            if (muvelet == "/")
            {
                osztas(elso, masodik);
            } else if (muvelet == "*")
            {
                Console.WriteLine(szorzas(elso, masodik));
            }
            else if (muvelet == "+")
            {
                osszeadas(elso, masodik);
            } else
            {
                kivonas(elso, masodik);
            } 

                Console.ReadKey();
        }
        static void osztas(int a, int b)
        {
            int eredmeny = a / b;
            Console.WriteLine(eredmeny);
        }
        static int szorzas(int a, int b) {
            return a * b;
        }
        static void osszeadas(int a, int b) {
            
            Console.WriteLine(a + b);
        }
        static void kivonas(int a, int b)
        {
          
            Console.WriteLine(a - b);
        }
    }
}
