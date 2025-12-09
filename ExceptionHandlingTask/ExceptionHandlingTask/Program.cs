using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandlingTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int password = 1234;
                int attempts = 1;
                while (attempts <= 3)
                {
                    Console.WriteLine("Enter the Password: ");
                    int UserPassword = int.Parse(Console.ReadLine());
                    if (password == UserPassword)
                    {
                        Console.WriteLine("Successfully Logged in");
                    }
                    else
                    {
                        Console.WriteLine("Wrong password");
                        attempts++;
                    }
                }
                throw new Exception("Maximum attempts Reached. Exit the Application");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block executed :: ");
            }
        }
    }
}
