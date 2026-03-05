using System;

class Program
{
    // Función recursiva para calcular el valor del activo
    static double CalcularDepreciacion(double valorInicial, double r, int t)
    {
        // Caso base
        if (t == 0)
        {
            return valorInicial;
        }

        // Caso recursivo
        return CalcularDepreciacion(valorInicial, r, t - 1) * r;
    }

    static void Main()
    {
        double V; // valor inicial
        double d; // tasa de depreciación
        int t;    // años

        Console.Write("Ingrese el valor inicial del activo: ");
        V = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la tasa de depreciación anual (%): ");
        d = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese los años de uso: ");
        t = Convert.ToInt32(Console.ReadLine());

        if (t < 0)
        {
            Console.WriteLine("Error: Los años no pueden ser negativos.");
            return;
        }

        double r = 1 - (d / 100.0);

        double valorFinal = CalcularDepreciacion(V, r, t);

        Console.WriteLine($"Valor del activo después de {t} años: {valorFinal:F2}");
    }
}