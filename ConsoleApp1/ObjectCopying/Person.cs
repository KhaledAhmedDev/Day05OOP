using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp1.ObjectCopying
{


    internal  class Person:ICloneable
    {
        public int Age;
        public string Name;
        public string[] Phones;

        public Address HomeAddress;

        //static Attrbiute ,field
        private static   int PersonCount;// Shared between all instances :high frequency Heap : Loader Heap 
        public static string DefaultCity;

        //Static field/attrbiute => can be intialized or assigned at declaration /static Method /Static Ctor



        //Static Property: just deal with static attrbiutes not non static attrbiutes

        public static int TotalPeople
        {
            get {  return PersonCount; }
            set { PersonCount = value; }
        }



        //Static Method => access static members [data] and static readOnly ,Const

        public static Person CreatePerson()
        {

            DefaultCity = "Cairo";

            return new Person(0,"Anynomous",new Address("Alex"));
        }



        //Static CONSTRUCTOR:
        //1-Used to intilaize static members in class
        //2-Called automatically by CLR , canot called manually
        //3-Called one time only [before first use of class]
        //4-Cannot take any paramters
        //5-They are always private and cannot be explitly called [cannot write access modifiers]


        static Person()
        {
            DefaultCity = "Giza";
        }



        public Person()
        {
            Name = "";
            Phones = Array.Empty<string>();
            HomeAddress = new Address();
        }


        //Paramterized Constructor
        public Person(int age,string name,Address homeAddress)
        {
            Age = age;
            Name = name;
            HomeAddress = homeAddress;
            Phones = Array.Empty<string>();
            PersonCount++;
        }


        //Shallow Copy :using MemberWiseClone()
        //Copy Each field ,Age: Copy by value, Home Address,Phone Shared
        //Created new object and copy its field values
        //Attrbiutes :Valuetype => copy actual data
        //Attrbiutes :Reference Type :Copy references [Shared nested Types]
        //Faster Than Deepcopy


        //New person +Shared [Address-Phone]
        public Person ShallowCopy()
        {
           
            return (Person) MemberwiseClone();
        }
        //Object Member Method -Non Static => Create Object from Class Person to Call it


        public object Clone()
        {
            return ShallowCopy();
        }


        //Deep Copy=> new Person + new address new phone copy
         // copy =original.DeepCopy()
         //Deep Copy stores copies of values+new copy nested types
        public Person DeepCopy()  //Factory Method 
        {
            Person copy =(Person) MemberwiseClone();
            // Shallow copy for value type attrbiutes
            // Seperate reference type attrbiutes [address-phones]

            copy.HomeAddress = HomeAddress is null?new Address():new Address(HomeAddress.City);
            copy.Phones = Phones is null ? Array.Empty<string>() : (string[])Phones.Clone();


            return copy;
        }


        // Copy Ctor : ctor that copies from another object of same class [Deep Copy]
        

        public Person(Person original)
        {
            if (original is null)
                throw new ArgumentNullException(nameof(original), "Original passed object is null");

            Name = original.Name??"";
            Age = original.Age;
            HomeAddress = original.HomeAddress is null ? new Address() : new Address(original.HomeAddress.City);

            Phones= original.Phones is null?Array.Empty<string>(): (string[])original.Phones.Clone();


            PersonCount++;
        }



        public override string ToString()
        {

            string city = HomeAddress is null ? " " : HomeAddress.City;
            string phones = Phones is null ? " " : string.Join(", ", Phones);   // x,y,z
            return $"{Name}, {Age} , {city} ,[{phones}]";
        }
        
    }
}
