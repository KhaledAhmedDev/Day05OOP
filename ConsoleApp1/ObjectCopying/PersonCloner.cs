using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ConsoleApp1.ObjectCopying
{

    // Deep Copy Person
    //Eleminate Manual deep copy
    // Helper Class-Utility:Can not create object

    // Serialization=> C# Obj into json string
    //Deserailize  => json turn into C# Obj

    // new Person ,New address ,new Phones [Deep Copy]

    // = => Same Person [Same Identity]
    // ShallowCopy =>new Person ,Share same nested Type
    //Deep Copy=> new person ,new address [manual]
    //Serialze => new Person ,new address [Auto : json]
    internal static class PersonCloner
    {



        // original Obj => serialization ==> json => Deserilaizaion => C# obj

        private static readonly JsonSerializerOptions options= new JsonSerializerOptions()
        {
            IncludeFields=true
        };

        public static Person DeepCopyUsingJson(Person orginal)
        {

            string json = JsonSerializer.Serialize(orginal, options);

            return JsonSerializer.Deserialize<Person>(json, options)!;
        }


    }
}
