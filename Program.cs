using System;

namespace generic_delegates
{
    class Program
    {
        // Method matching Predicate delegate
        public static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        static void Main(string[] args)
        {
            Predicate<int> p = IsEven;

            bool result = p(10);

            Console.WriteLine("Is number even? " + result);
        }
    }
}