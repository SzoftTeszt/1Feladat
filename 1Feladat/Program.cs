using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok= { 3, 7, 2, 9, 5 };

            Console.WriteLine(szamok.ToString());

            Console.WriteLine(szamok[0]); 
            Console.WriteLine(szamok[4]);
            Console.WriteLine(szamok.Length);

            for (int i = 0; i < szamok.Length; i++)
            {
                Console.Write(szamok[i]+", ");
            }

            Console.WriteLine();
            Console.WriteLine(String.Join("; ", szamok));

            Console.WriteLine("Args");
            Console.WriteLine(args.Length);

            for(int i = 0;i < args.Length;i++)
                Console.Write(args[i]+":");

            Console.ReadLine();
        }
    }
}