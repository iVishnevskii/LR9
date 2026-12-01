using System;

Console.Write("Введите первое число: ");
double a = double.Parse(Console.ReadLine());

Console.Write("Введите второе число: ");
double b = double.Parse(Console.ReadLine());

double sum = a + b;
double product = a * b;

Console.WriteLine($"{a} + {b} = {sum}");
Console.WriteLine($"{a} * {b} = {product}");