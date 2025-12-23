using System;

class Program
{
    static void Main()
    {
        int num = 17;
        bool isPrime = true;

        if (num <= 1)
        {
            isPrime = false;
        }
        else
        {
            for (int i = 2; i <= num / 2; i++)
            {
                if (num % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
        }

        if (isPrime)
        {
            Console.WriteLine("Prime number");
        }
        else
        {
            Console.WriteLine("Not a prime number");
        }
    }
}
