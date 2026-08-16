using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.ExtensionMethods
{
    internal static class IntExtensions
    {
        // 1234 :Reverse Int
        public static int Reverse(this int number)  // x.
        {
            int reverseNumber = 0, Reminder;

            while(number!=0)
            {
                Reminder = number % 10; // 1 % 10    1
                reverseNumber=reverseNumber *10 + Reminder; // 4*10 =40+3=4321
                number = number / 10;   //12/10 => 1
            }

            return reverseNumber;
        }
    }
}
