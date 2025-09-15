using System;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Elija opción: 1,2,3,4: ");
            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Ej1();
                    break;
                case 2:
                    Ej2();
                    break;
                case 3:
                    Ej3();
                    break;
                case 4:
                    Ej4();
                    break;
                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }
        }

        static void Ej1()
        {
            Console.Write("Valor de n: ");
            int n = int.Parse(Console.ReadLine());
            int suma = 0;

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine(i + "^2 = " + (i * i));
                suma += i * i;
            }
            Console.WriteLine("Suma = " + suma);
        }

        static void Ej2()
        {
            Console.Write("Tabla a mostrar: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i <= 12; i++)
            {
                Console.WriteLine(i + " x " + n + " = " + (i * n));
            }
        }

        static void Ej3()
        {
            Random rnd = new Random();
            Console.Write("Valor de n: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                int num = rnd.Next(21);
                Console.Write(num + ": ");
                for (int j = 1; j <= num; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        static void Ej4()
        {
            Console.Write("Valor de n: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = n; i >= 1; i--)
            {
                Console.Write(i + ": ");
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
