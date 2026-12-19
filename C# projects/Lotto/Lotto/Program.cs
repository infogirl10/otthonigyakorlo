using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lotto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            //Tömbök és listák
            //10-elemű tömb létrehizása
            //int[] tomb = new int[10];
            //Lista létrehozása:
           //List<int> lista = new List<int>();
            //tömb és lista feltöltése random számokkal
           /* for (int i = 0; i < 10; i++)
            {
                tomb[i] =rnd.Next(1,100);
                int x=rnd.Next(1,100);
                list.Add(i);
            }*/
            //ötös lottó:1-90 között--> 5 db random szám megjelölése
            //do while ciklus
            int[] otoslotto = new int[5];
            //tömb feltöltése:
           /* for (int i = 0; i < 5; i++)
            {
                //tömb i-edik elemének feltöltése random számokkal 1 és 90 között.
                otoslotto[i] = rnd.Next(1, 90);
                //tömb értékek kiíratása
                Console.WriteLine(otoslotto[i]);
            }*/
            Console.WriteLine("Lista");
            List<int> lotto5 = new List<int>();
            int sors;
            for (int i = 0; i < 5; i++)
            {
                do
                {
                    sors = rnd.Next(1, 91);
                } while (lotto5.Contains(sors));
                lotto5.Add(sors);
             
            }
            for (int i = 0; i < lotto5.Count; i++)
            {
                Console.WriteLine(lotto5[i]);
            }


            Console.ReadKey();

        }
    }
}
