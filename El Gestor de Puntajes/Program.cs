using System;

class Program
{
    static void Main()
    {
        int[] puntuaciones = { 1500, 3200, 800, 5400, 2100, 4900 };
        int mejorPuntaje = puntuaciones[0];
        double promedio = 0;
        for (int i = 0; i < puntuaciones.Length; i++)
        {
            if(mejorPuntaje < puntuaciones[i])
            {
                mejorPuntaje = puntuaciones[i];
            }
            promedio += puntuaciones[i];
        }
        Console.WriteLine(mejorPuntaje);
        Console.WriteLine(promedio /= puntuaciones.Length);
    }
}