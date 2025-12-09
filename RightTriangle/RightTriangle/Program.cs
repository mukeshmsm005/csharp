using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RightTriangle
{
     class Program
    {
        

        
        static void Main()
        {

            for (int i = 1; i <= 4; i++)
            {


                for (int j = 1; j <= i; j++)
                {
                    if (i >= j)
                    {
                        Console.Write(i);

                    }


                    else
                    {
                        Console.WriteLine("");
                    }
                }
                Console.WriteLine("");


            }



            for (int i = 1; i < 5; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (i % 2 == 0)
                    {


                        Console.Write("*");
                    }
                    else
                        Console.Write(j + i);
                }
                Console.WriteLine();
            }



            //int rows = 4;

            for (int i=1; i<5;i++)
            {
                for (int j=0; j<i;j++)
                {
                    if (j % 2 == 0)
                    {


                        Console.Write(j + i);
                    }
                    else
                        Console.Write("*");
                }
                Console.WriteLine();
            }

            for (int i = 1; i <= 4; i++)
            {
                

                for (int j=1; j <= i; j++)
                {
                    if (i >= j)
                    {
                     Console.Write(i);
                     
                    }

                    
                    else
                    {
                        Console.WriteLine(" ");
                    }
                }
                Console.WriteLine(" ");    


            }


        }
    }
}
