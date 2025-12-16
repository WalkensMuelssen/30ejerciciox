using System;

class Program
{
    static void Main()
    {
        string deporte;
        int vole = 0, fut = 0, aje = 0, basq = 0;
        int c = 1;

        Console.WriteLine("LOS DEPORTES A INGRESAR SON:");
        Console.WriteLine("FUTBOL, BASQUET, VOLEY y AJEDREZ");
        Console.WriteLine("");

        do
        {
            Console.Write("Ingrese deporte de la persona Nº {0}: ", c);
            deporte = Console.ReadLine().ToLower();

            if (deporte == "voley")
            {
                vole++;
            }
            else if (deporte == "futbol")
            {
                fut++;
            }
            else if (deporte == "basquet")
            {
                basq++;
            }
            else if (deporte == "ajedrez")
            {
                aje++;
            }
            else
            {
                Console.WriteLine("Error: deporte no válido");
                c--; // no contar si es inválido
            }

            c++;

        } while (c <= 400);

        Console.WriteLine("");
        Console.WriteLine("RESULTADOS FINALES");
        Console.WriteLine("------------------");
