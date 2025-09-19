using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


class Program
{
    static void Main()
    {
        int opcion;
        do
        {
            Console.WriteLine("####### MENÚ DE ÁREAS ########");
            Console.WriteLine("1. Área de un Rectángulo");
            Console.WriteLine("2. Área de un Círculo");
            Console.WriteLine("3. Área de un Trapecio");
            Console.WriteLine("4. Salir");
            Console.Write("Elige una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingresa la base del rectángulo: ");
                    double baseRect = double.Parse(Console.ReadLine());
                    Console.Write("Ingresa la altura del rectángulo: ");
                    double alturaRect = double.Parse(Console.ReadLine());
                    Console.WriteLine($"El área del rectángulo es: {AreaRectangulo(baseRect, alturaRect)}");
                    break;

                case 2:
                    Console.Write("Ingresa el radio del círculo: ");
                    double radio = double.Parse(Console.ReadLine());
                    Console.WriteLine($"El área del círculo es: {AreaCirculo(radio)}");
                    break;

                case 3:
                    Console.Write("Ingresa la base mayor del trapecio: ");
                    double baseMayor = double.Parse(Console.ReadLine());
                    Console.Write("Ingresa la base menor del trapecio: ");
                    double baseMenor = double.Parse(Console.ReadLine());
                    Console.Write("Ingresa la altura del trapecio: ");
                    double alturaTrap = double.Parse(Console.ReadLine());
                    Console.WriteLine($"El área del trapecio es: {AreaTrapecio(baseMayor, baseMenor, alturaTrap)}");
                    break;

                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.");
                    break;
            }

            Console.WriteLine(); 
        }
        while (opcion != 4);
    }

    static double AreaRectangulo(double baseR, double altura)
    {
        return baseR * altura;
    }

    static double AreaCirculo(double radio)
    {
        return Math.PI * Math.Pow(radio, 2);
    }

    static double AreaTrapecio(double baseMayor, double baseMenor, double altura)
    {
        return ((baseMayor + baseMenor) / 2) * altura;
    }
















}