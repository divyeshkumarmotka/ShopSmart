using System;
using System.Collections.Generic;
using System.Text;

namespace ShopSmart.Demo
{
    public class DemoFile
    {
        public static void demo()
        {
            // Copy Pass or only value assign not refrence assign

            int a = 10;
            int b = a;
            Console.WriteLine($"a :- {a} and b :- {b}");

            b += a;

            Console.WriteLine($"a :- {a} and b :- {b}");

            // Reference Assign not only value
            // 

            int[] arr  = { 1, 2, 3 };

            int[] arr2 = arr;

            Console.WriteLine($"brfor change :- {arr[0]}");

            arr2[0] = 2;

            Console.WriteLine($"after change :- {arr[0]}");

        }

    }
}
