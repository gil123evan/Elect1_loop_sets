using System;

class Program
{
    static void Main()
    {
        int num = 1;

        while (num <= 50)
        {
            if (num % 2 != 0)
            {
                Console.WriteLine(num);
            }
            num++;
        }
    }
}
