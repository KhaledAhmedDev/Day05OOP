using ConsoleApp1.ObjectCopying;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.ExtensionMethods
{
    internal static class PersonExtensions
    {


        //p1.IsAdult(string name)
        // To Pass any extra parameters in extension method
        //1-Caller parameter
        public static bool isAdult(this Person human,string name)
        {
            return human.Age > 21;
        }
    }
}
