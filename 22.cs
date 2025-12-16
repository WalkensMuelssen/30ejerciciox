using System;

class Program
{
    static void Main()
    {
        double ladoA, ladoB, ladoC, s, areaTriangulo;

        Console.Write("Ingrese lado A: ");
        ladoA = double.Parse(Console.ReadLine());

        Console.Write("Ingrese lado B: ");
        ladoB = double.Parse(Console.ReadLine());

        Console.Write("Ingrese lado C: ");
        ladoC = double.Parse(Console.ReadLine());

        // Semiperímetro
        s = (ladoA + ladoB + ladoC) / 2;

        // Área del triángulo (Fórmula de Herón)
        areaTriangulo = Math.Round(
            Math.Sqrt(s * (s - ladoA) * (s - ladoB) * (s - ladoC)), 2);

        Console.WriteLine("");
        Console.WriteLine("El área del triángulo es: " + areaTriangulo);

        Console.ReadLine();
    }
}
