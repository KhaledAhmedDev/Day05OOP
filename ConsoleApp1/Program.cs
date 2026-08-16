using ConsoleApp1.ExtensionMethods;
using ConsoleApp1.ObjectCopying;

namespace ConsoleApp1
{

    class Test
    {
        public static int x;
    }
    internal class Program
    {
        
        static void Main(string[] args)
        {
            #region Shallow Copy

            #region Ex01-Value Types

            //int x = 10;
            //int y = x;

            //Console.WriteLine($"X={x}");
            //Console.WriteLine($"y={y}");

            //y = 20;
            //Console.WriteLine("After Change");

            //Console.WriteLine($"X={x}");
            //Console.WriteLine($"y={y}");  //Variables are independent

            #endregion

            #region Ex02- Reference Type Shallow Copy

            //Person p1 = new Person(26, "Khaled",new Address("Giza"));
            //Person p2 = p1;

            //Shallow copy
            //using = operator
            //Copy reference [address] of object not object it self
            // Both p1 & p2 has same identity [refer to same object]

            //Console.WriteLine($"Same identity? {object.ReferenceEquals(p1,p2)}");

            //Console.WriteLine($"P1 Hash =>{p1.GetHashCode()} , P2 Hash=>{p2.GetHashCode()}");

            //p2.Age = 30;
            //Console.WriteLine($"{p1.Age}==={p2.Age}");


            //Shallow Copy [Memberwise Clone]

            //Person original = new Person(26, "Khaled", new Address("Giza"));
            //Person copy = original.ShallowCopy();  //NEW OBJECT

            // Create new copy Person
            //Age Value Type => independent
            //HomeAddress,Phones => refrence copy [Address]
            //Shallow Copy=> create new person+shared address


            //Console.WriteLine($"Same Identity? {object.ReferenceEquals(original,copy)}");

            //Console.WriteLine($"Original:{original.GetHashCode()}===Copy:{copy.GetHashCode()}");

            //Console.WriteLine($"Original.Address :{original.HomeAddress.GetHashCode()}==== Copy.Address :{copy.HomeAddress.GetHashCode()}");


            //Console.WriteLine(original.Age);
            //Console.WriteLine(copy.Age);


            //copy.Age = 32;
            //Console.WriteLine(original.Age);
            //Console.WriteLine(copy.Age);



            //original.HomeAddress.City = "Cairo";

            //Console.WriteLine(original.HomeAddress.City);
            //Console.WriteLine(copy.HomeAddress.City);



            //Shallow Copy using Clone Method:
            //Person original = new Person(26, "Khaled", new Address("Giza"));
            //Person copy =(Person) original.Clone();



            //Console.WriteLine($"Same Identity? {object.ReferenceEquals(original, copy)}");

            //Console.WriteLine($"Original:{original.GetHashCode()}===Copy:{copy.GetHashCode()}");

            //Console.WriteLine($"Original.Address :{original.HomeAddress.GetHashCode()}==== Copy.Address :{copy.HomeAddress.GetHashCode()}");


            //Console.WriteLine(original.Age);
            //Console.WriteLine(copy.Age);






            #endregion


            #endregion

            #region Deep Copy
            //1] Deep Copy Manual

            //Person original = new Person(26, "Khaled", new Address("Giza"));
            //original.Phones = new string[] { "01013337875" };


            //Person deepCopy = original.DeepCopy();
            //deepCopy.HomeAddress.City = "Cairo";
            //deepCopy.Phones[0] = "01033345467";

            //Console.WriteLine($"Original Person Address :{original.HomeAddress.City}   , Copied person Address :{deepCopy.HomeAddress.City}");
            //Console.WriteLine($"Original Person Phone :{original.Phones[0]}  , Copied Person Phone :{deepCopy.Phones[0]}");



            //Console.WriteLine($"Same Identity : {object.ReferenceEquals(original.HomeAddress,deepCopy.HomeAddress)}");



            // 2] Copy Ctor
            //Person original = new Person(26, "Khaled", new Address("Giza"));

            //original.Phones = new string[] { "01090765544", "0113435671" };

            //Person copy = new Person(original); // Deep Copy

            //copy.HomeAddress.City = "Cairo";
            //copy.Phones = new[] { "0109998523" };


            //Console.WriteLine($"Original Person Address :{original.HomeAddress.City}   , Copied person Address :{copy.HomeAddress.City}");
            //Console.WriteLine($"Original Person Phone :{original.Phones[0]}  , Copied Person Phone :{copy.Phones[0]}");



            //Console.WriteLine($"Same Identity : {object.ReferenceEquals(original, copy)}");



            // 3-Deep Copy [Person Cloner [Serialize]

            //Person original= new Person(28,"omar",new Address("Alex"));
            //original.Phones = new string[] { "01013339796", "01070957781" };

            //Person copy = PersonCloner.DeepCopyUsingJson(original);

            ////Console.WriteLine(copy);



            //// copy.HomeAddress.City = "Cairo";

            ////// Console.WriteLine(original);


            //Console.WriteLine($"Same Identity :{object.ReferenceEquals(original,copy)}");
            #endregion


            //Person p1 = new Person(27, "Ahmed", new Address("Giza"));
            //Person p2 = new Person(27, "khaled", new Address("cairo"));
            //Person p3 = new Person(27, "ziad", new Address("alex"));
            //Static Field

            //static Property
            //Console.WriteLine(Person.TotalPeople);


            //Static Method

            // Person any=Person.CreatePerson();




            //Static Constructor
            // 3 ways : class to be used
            // 1- new Person ()
            //Person p1 = new Person(30, "Ziad", new Address("Gharbia"));
            //2-Access Static Member  [Methods]
            //Person.CreatePerson();
            //3- Inheritance from Your class [Object child class]

            //Student s=new Student();



            //int x = 1234;
            //int y = 5678;
            //Console.WriteLine(y.Reverse());

            //Console.WriteLine(x.Reverse());


            Person p1 = new Person(22, "Ahmed", new Address("Mahla"));

            // Console.WriteLine( PersonExtensions.isAdult(p1));

            // Console.WriteLine(  p1.isAdult());
            int[] arr = { 1, 2, 3 };


        }
    }
}
