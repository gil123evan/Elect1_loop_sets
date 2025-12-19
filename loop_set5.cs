using System;

class Program
{
    static void Main()
    {
        int num;
        int digit;
        int sum = 0;

        Console.Write("Enter a number: ");
        num = Convert.ToInt32(Console.ReadLine());

        do
        {
            digit = num % 10;

            if (digit % 2 != 0)
            {
                sum = sum + digit;
            }

            num = num / 10;

        } while (num != 0);

        Console.WriteLine("Sum of odd digits: " + sum);
    }
}
