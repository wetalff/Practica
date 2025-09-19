using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main()
    {
        Console.WriteLine($"{CalcularAreaTriangulo(4, 2)}");
    }




    static double CalcularAreaTriangulo(double baseT, double altura)
    {
        return (baseT * altura) / 2;
    }































}