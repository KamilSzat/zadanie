using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class UlamkiApp
    {
        static private int Max(int a, int b)
        {
            if (a >= b)
            {

                return a;

            }

            return b;

        }
        static void Main(string[] args)
        {
           int k1=Max(7, 7);

            Console.WriteLine($"{k1}");
        }
    }
}
