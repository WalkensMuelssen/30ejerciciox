using System;

class Program
{
    static void Main()
    {
        double caja, egreso, totalEgresos, restoCaja;
        int cont;

        caja = 371;          // $3.71 representado como 371
        totalEgresos = 0;
        cont = 0;

        do
        {
            cont = cont + 1;
            Console.Write("Ingrese egreso Nº{0}: ", cont);
            egreso = double.Parse(Console.ReadLine());

            if (egreso != -1)
            {
                totalEgresos = totalEgresos + egreso;
            }

        } while (egreso != -1);

        restoCaja = caja - totalEgresos;

        Console.WriteLine("");
        Console.WriteLine("El total de egresos es: {0}", totalEgresos);
        Console.WriteLine("El monto restante en caja es: {0}", restoCaja);

        Console.ReadLine();
    }
}
