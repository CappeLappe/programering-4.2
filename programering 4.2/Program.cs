using System;
using System.Diagnostics;

namespace prgramering
{
    class Program
    {
        static void Main()
        {
            int tal = 0;
            uppgift(tal);
        }
        static void uppgift(int tal)
        {
            Console.Clear();
            Console.WriteLine("vill du skriva ett tal");
            Console.WriteLine("1 för ja");
            Console.WriteLine("2 för nej");
            switch
                (Console.ReadLine())
            {

                case "1":
                    Console.Clear();
                    Console.WriteLine("skriv ett heltal");
                    int tal2 = Convert.ToInt32(Console.ReadLine());

                    if (tal > tal2)
                    {
                        tal = tal;
                    }
                    else if (tal < tal2)
                    {
                        tal = tal2;
                    }
                    else
                    {
                        tal = tal;
                    }
                    Console.WriteLine("vill du skriva ett nytt tal ");
                    Console.WriteLine("1 för ja");
                    Console.WriteLine("2 för nej");
                    break;
                case "2":
                    Console.Clear();
                    Console.WriteLine("det högsta talet är " + tal);
                    Console.ReadKey();
                    break;
                default:
                    Console.WriteLine("ogiltigt val");
                    break;
            }
            uppgift(tal);
        }
    }   
}
