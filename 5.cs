using System;

class Program
{
    static void Main()
    {
        int opcion;
        int tiempo, dias, horas, minutos, resto;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 05 =====");
            Console.WriteLine("Convertir minutos a días, horas y minutos");
            Console.WriteLine("1. Ingresar tiempo en minutos");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese el tiempo en minutos: ");
                    tiempo = int.Parse(Console.ReadLine());

                    if (tiempo >= 0)
                    {
                        dias = tiempo / 1440;        // 1 día = 1440 minutos
                        resto = tiempo % 1440;      // minutos sobrantes
                        horas = resto / 60;         // 1 hora = 60 minutos
                        minutos = resto % 60;

                        Console.WriteLine(
                            "\nEquivale a {0} días, {1} horas y {2} minutos",
                            dias, horas, minutos);
                    }
                    else
                    {
                        Console.WriteLine(
                            "\nEl tiempo no puede ser negativo");
                    }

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
