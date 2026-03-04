// See https://aka.ms/new-console-template for more information
using System;
using System.Linq.Expressions;
using HelloCSharp;

namespace HelloCSharp
{


public class Operations
    {
        public static double Calculate(double num1, double num2, string op)
        {
            switch (op)
            {
                case "+":
                    return num1 + num2;
                case "-":
                    return num1 - num2;
                case "*":
                    return num1 * num2;
                case "/":
                    if (num2 != 0)
                        return num1 / num2;
                    else
                        throw new DivideByZeroException("Cannot divide by zero!");
                default:
                    throw new ArgumentException("Invalid operation. Use +, -, *, or /");
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Entrer le premier nombre: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

    
        Console.WriteLine("Enter le symbole d'operation (+, - , *, /) :");
        string? op =  Console.ReadLine();

        Console.WriteLine("Entrer le douxieme nombre:");
        double num2 =  Convert.ToDouble(Console.ReadLine());
        try
        {
            if (op == null)
                throw new ArgumentException("Operation cannot be null");
            double result = Operations.Calculate(num1, num2, op);
            Console.WriteLine("resultat = " + result);
        }
        catch (System.Exception ex)
        {
            Console.Write("error : " + ex.Message);
        }
    }
}
