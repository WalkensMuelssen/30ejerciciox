using System;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ DE OPCIONES =====");
            Console.WriteLine("1. Calcular salario de trabajador");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    // EJERCICIO 01
                    double tarifa, horasTrabajadas, horasExtra, salario, tarifaExtra;

                    Console.Write("Ingrese horas trabajadas: ");
                    horasTrabajadas = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese tarifa por hora: ");
                    tarifa = double.Parse(Console.ReadLine());

                    if (horasTrabajadas >= 0 && horasTrabajadas <= 40)
                    {
                        salario = horasTrabajadas * tarifa;
                        Console.WriteLine("El salario es: " + salario);
                    }
                    else if (horasTrabajadas > 40)
                    {
                        horasExtra = horasTrabajadas - 40;
                        tarifaExtra = tarifa + (0.5 * tarifa);
                        salario = (40 * tarifa) + (horasExtra * tarifaExtra);
                        Console.WriteLine("El salario es: " + salario);
                    }
                    else
                    {
                        Console.WriteLine("Las horas trabajadas no pueden ser negativas");
                    }
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 0);
    }
}
