using System;

class Program
{
    static void Main()
    {
        double pi, radio, area, volumen, longitud;

        pi = 3.14;

        Console.Write("Ingrese el radio de la circunferencia: ");
        radio = double.Parse(Console.ReadLine());

        
        longitud = 2 * pi * radio;

       
        area = Math.Round(pi * Math.Pow(radio, 2), 2);

       
        volumen = Math.Round((4.0 / 3.0) * pi * Math.Pow(radio, 3), 2);

        Console.WriteLine("");
        Console.WriteLine("Longitud de la circunferencia: " + longitud);
        Console.WriteLine("Área del círculo: " + area);
        Console.WriteLine("Volumen de la esfera: " + volumen);

        Console.ReadLine();
    }
}
