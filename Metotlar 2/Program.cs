using System.Numerics;

namespace HelloWorld
{
    internal class Program
    {
        /*
        int Pow(int baseNumber, int exponent)
        {
            int result = 1;
            for (int i = 1; i <= exponent; i++)
            {
                result *= baseNumber;
            }

            return result;

        }
        */
        
        static void Main1(string[] args)
        {
            /* Metotlar (Fonksiyonlar) 
            * f(x)  = 10x + 5
            * f(6) = 10*6 + 5 = 65
            * f(x, y, z) = 2x + 10y + z
            * f(10, 1, 5) = 2*10 + 10*1 + 5 = 35
            */
            /*
            Console.WriteLine(Pow(2, 3));

            int baseNumber = 2;
            int exponent = 3;
            int result = 1;

            for(int i = 1; i <= exponent; i++)
            {
                result *= baseNumber;
            }

            Console.WriteLine(result);

            baseNumber = 3;
            exponent = 2;
            result = 1;

            for (int i = 1; i <= exponent; i++)
            {
                result *= baseNumber;
            }

            Console.WriteLine(result);

            // Aslında bu işlemi bir metot haline getirip, istediğimiz kadar kullanabiliriz.

            */

        }
    
        /*
        static void Sum(int a, int b)
        {
            int result = a + b;
            Console.WriteLine(result);
        }

        static void Main(string[] args)
        {
            // Return ve Void Metotlar

            Sum(3, 1);

        }*/
        /*
        // int result = Sum(3, 1);  Return tipli metotlar, bir değer döndürür. Bu değeri bir değişkene atayabiliriz.
        static int Sum(int a, int b)
        {
            int result = a + b;
            return result;
        }

        static void Main(string[] args)
        {
            // Return ve Void Metotlar

            int result = Sum(3, 1);
            Console.WriteLine(result);
        }*/

        static int Sum(int a, int b)
        {
            return a + b;
        }

        static int Sum(int a, int b, int c)
        {
            return a + b + c;
        }

        static double Sum(double a, double b)
        {
            return a + b;
        }

        static void Main(string[] args)
        {
            // Metot Aşırı Yükleme (Overloading)
            // sum(int,int) şeklinde saklanıyor geriye de int tanımlanıyor
            // int sum(int, int,int) şeklinde saklanıyor geriye de int tanımlanıyor
            // int sum(int, double, int) şeklinde saklanıyor geriye de int tanımlanıyor
            // double sum(double, double) şeklinde saklanıyor geriye de double tanımlanıyor

            Console.WriteLine(Sum(2, 3));
            Console.WriteLine(Sum(2, 3, 4));
            Console.WriteLine(Sum(1.2 , 2.3));
            
        }
    }
}