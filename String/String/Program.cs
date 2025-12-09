using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace directbatch
{
    class Order
    {
        public string ProductName { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

    }
    internal class ListDemo
    {
        //Syntax

        //List<DataType> List_name = new List<datatype>();

        static void Main()
        {
            List<int> numbers = new List<int>();

            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);

            foreach (int num in numbers)
            {
                Console.WriteLine("numbers = " + num);
            }
            Console.WriteLine();
            numbers.Remove(20);


            foreach (int num in numbers)
            {
                Console.WriteLine("numbers = " + num);
            }

            List<string> names = new List<string> { "Jhon", "Siva", "Raj" };

            foreach (string nam in names)
            {
                Console.WriteLine("User names = " + nam);
            }

            Console.WriteLine();

            List<Order> ClassList = new List<Order>();

            ClassList.Add(new Order { ProductName = "Laptop", ProductId = 123, Quantity = 7 });


            foreach (Order p in ClassList)
            {
                Console.WriteLine($"product Name : {p.ProductName}, Product Id: {p.ProductId}, Quantity : {p.Quantity}");
            }

        }
    }
}


//namespace directbatch
//{
//    internal class StringDemo
//    {
//        static void Main()
//        {
//            string name = "Hello";

//            name += " world";

//            Console.WriteLine("name : " + name);
//            Console.WriteLine(name.GetType());

//            StringBuilder sd = new StringBuilder("Hello ");

//            sd.Append("Jhon");

//            Console.WriteLine(sd);

//            Console.WriteLine(sd.GetType());


//            //AppendLine();

//            StringBuilder str = new StringBuilder();
//            str.AppendLine("First Line");
//            str.AppendLine("Second Line");

//            Console.WriteLine(str);
//            Console.WriteLine();

//            //clear();
//            str.Clear();

//            Console.WriteLine("str = " + str);

//            //replace();

//            str.Append("Hello world");
//            str.Replace("world", "c#");

//            //Hello C#
//            Console.WriteLine(str);

//            //remove();


//            Console.WriteLine("Removed String : " + str.Remove(3, 5));

//            Console.WriteLine(str);

//            StringBuilder n = new StringBuilder("Ajith");

//            n.Insert(5, " Kumar");

//            Console.WriteLine(n);

//            string user_name = n.ToString();

//            Console.WriteLine(user_name.GetType());



//        }
//    }
//}