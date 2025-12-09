using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Excep
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Start of the application: ");
            Console.WriteLine("Arithmetic Expression: ");
            Console.WriteLine("Enter a first value: ");
            try
            {
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter a second value: ");
                int b = int.Parse(Console.ReadLine());
                int c = a / b;
                Console.WriteLine("Division Result: " + c);
                throw new Exception("password is incorrect");
            }


            //exception
            //{
            //    Public virtual string message = null;
            //}
            //divide:exception
            //{
            //public override string message = "Attempt to divide by zero";
            //}
        
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            finally
            {
                Console.WriteLine("Finally block executed :: ");
            }
            Console.WriteLine("End of Arithmetic Expression");
            Console.WriteLine("Rest of the code ");
            Console.WriteLine("Rest of the Application:");
        }
    }
}
