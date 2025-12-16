using System;

class Program
{
    static void Main()
    {
        int opcion;
        double nota;
        int aprobadas, desaprobadas;
        double sumaTotal, sumaAprobadas, sumaDesaprobadas;
        double promedio, promedioAprobadas, promedioDesaprobadas;
        string resp;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 09 =====");
            Console.WriteLine("Análisis de notas de un estudiante");
            Console.WriteLine("1. Ingresar notas y calcular resultados");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    aprobadas = 0;
                    desaprobadas = 0;
                    sumaTotal = 0;
                    sumaAprobadas = 0;
                    sumaDesaprobadas = 0;

                    do
                    {
                        Console.Write("\nIngrese la nota (0 - 20): ");
                        nota = double.Parse(Console.ReadLine());

                        if (nota >= 0 && nota <= 20)
                        {
                            sumaTotal += nota;

                            if (nota > 10.5)
                            {
                                aprobadas++;
                                sumaAprobadas += nota;
                            }
                            else
                            {
                                desaprobadas++;
                                sumaDesaprobadas += nota;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Nota fuera de rango");
                        }

                        Console.Write("¿Desea ingresar otra nota? (si/no): ");
                        resp = Console.ReadLine().ToLower();

                    } while (resp == "si");

                    promedio = Math.Round(
                        sumaTotal / (aprobadas + desaprobadas), 1);

                    promedioAprobadas = (aprobadas > 0)
                        ? Math.Round(sumaAprobadas / aprobadas, 1)
                        : 0;

                    promedioDesaprobadas = (desaprobadas > 0)
                        ? Math.Round(sumaDesaprobadas / desaprobadas, 1)
                        : 0;

                    Console.Clear();
                    Console.WriteLine("Cantidad de aprobadas: " + aprobadas);
                    Console.WriteLine("Cantidad de desaprobadas: " + desaprobadas);
                    Console.WriteLine("Promedio de aprobadas: " + promedioAprobadas);
                    Console.WriteLine("Promedio de desaprobadas: " + promedioDesaprobadas);
                    Console.WriteLine("Promedio general: " + promedio);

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
