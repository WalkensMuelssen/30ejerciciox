using System;

class Program
{
    static void Main()
    {
        int opcion;
        double horasTrabajadas, tarifa, salario;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 08 =====");
            Console.WriteLine("Cálculo del salario de un trabajador");
            Console.WriteLine("1. Calcular salario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese las horas trabajadas: ");
                    horasTrabajadas = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese la tarifa por hora: ");
                    tarifa = double.Parse(Console.ReadLine());

                    if (horasTrabajadas >= 0 && tarifa >= 0)
                    {
                        salario = horasTrabajadas * tarifa;
                        Console.WriteLine(
                            "\nEl salario del trabajador es: {0}", salario);
                    }
                    else
                    {
                        Console.WriteLine(
                            "\nLas horas y la tarifa no pueden ser negativas");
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
