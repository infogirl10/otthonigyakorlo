using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgramozasiTetelek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Adatstruktura a programozási tétekhez
            List<int> list=new List<int>();
            Random rnd = new Random();

            for (int i = 0; i < 10; i++)
            {
                int x=rnd.Next(1,100);
               list.Add(x);
                Console.Write(x+"\t");
            }
            Console.WriteLine();
            //Programozási tételek
            //1.Maximum kiválasztás
            int max = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i]>max)
                {
                    max = list[i];
                }
            }
            Console.WriteLine("A lista legnagyobb eleme: "+max);
            //Minimumkiválasztás
            int min = list[0];
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] < min) {
                    min = list[i];
                }
            }
            Console.WriteLine("A lista legkisebb eleme: " + min);
            //Összegzés+Megszámlálás
            int paros = 0;
            int paratlan = 0;
            int parososszeg = 0;
            int paratlanosszeg = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i]%2==0)
                {
                    paros++;
                    parososszeg=parososszeg+list[i];
                }
                else
                {
                    paratlan++;
                    paratlanosszeg = paratlanosszeg + list[i];
                }

            }
            Console.WriteLine("A páros számok mennyisége: "+paros+" db"
                +" És az összege:"+parososszeg +
                "\n"+"A páratlan számok mennyisége: "+paratlan+" db"+" És az összege:"+paratlanosszeg);
            //Szétválogatás
            List<int> parosL=new List<int>();
            List<int> paratlanL = new List<int>();
            for (int i = 0; i < list.Count; i++)
            {
                
                if (list[i]%2==0)
                {
                    parosL.Add(list[i]);
                }
                else
                {
                    paratlanL.Add(list[i]);
                }
                
            }
            Console.WriteLine("A páros lista elemei:");
            for (int i = 0; i < parosL.Count; i++)
            {
                Console.Write(parosL[i]+"\t");
            }

            Console.WriteLine();
            Console.WriteLine("A páratlan lista elemei:");
            for (int i = 0; i < paratlanL.Count; i++)
            {
                Console.Write(paratlanL[i] + "\t");
            }
            //Egyszerű cserés rendezés
            for (int i = 0; i < list.Count-1; i++)
            {
                for (int j = i+1; j < list.Count; j++)
                {
                    if (list[i] > list[j])
                    {
                        int temp = list[i];
                        list[i] = list[j];
                        list[j] = temp; 
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine("Rendezett lista");
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i]+"\t");
            }
            //több dimenziós tömbök
            Console.WriteLine();
            Console.WriteLine("Több dimenziós tömbök:");
            int [,]tomb= new int[5,5];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    int x = rnd.Next(1, 100);
                    tomb[i,j] = x;
                }
            }
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Console.Write(tomb[i,j]+"\t");
                }
            }

            Console.ReadKey();
        }
    }
}
