using System;

class Program
{
    static void Main()
    {
        int opcion;
        string caracter;
        int x;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 16 =====");
            Console.WriteLine("Buscar la primera vocal ingresada");
            Console.WriteLine("1. Ingresar caracteres");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    x = 1;

                    do
                    {
                        Console.Write("Ingrese un carácter: ");
                        caracter = Console.ReadLine().ToLower();

                        if (caracter.Equals("a") || caracter.Equals("e") ||
                            caracter.Equals("i") || caracter.Equals("o") ||
                            caracter.Equals("u"))
                        {
                            x = 0;
                        }

                    } while (x == 1);

                    Console.WriteLine("\nLa primera vocal ingresada fue: " + caracter);
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;

                case 0:
                    Console.WriteLine("\nSaliendo del programa...");
                    break;

                default:
                    Console.WriteLine("\nOpción no válida");
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 0);
    }
}
