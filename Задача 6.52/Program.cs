
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        bool f = false;
        int t = n;
        while (t > 0)
        {
            if (t % 10 == 3)
            {
                f = true;
                break;
            }
            t /= 10;
        }
        Console.WriteLine($"{f}");
    }
}