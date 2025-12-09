using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrAY
{
    internal class Program
    {
       
    
        class gone
        {
            static void Main(string[] args)
            {

                //int[] a = { 1, 2, 3, 4, 5, 6, 4, 3, 2, 1, 7, 8, 9, 0 };
                //Console.WriteLine(a.Min());   //to find a minimum value 
                //Console.WriteLine(a.Max());    //to find a maximum value 
                //Console.WriteLine(a.Sum());     //to find a sum value 
                //Console.WriteLine(a.Average());     //to find a average value 
                //Console.WriteLine(a.Length);          //to find a length value 
                //Console.WriteLine(Array.IndexOf(a, 7));       //to find a index value 
                //Array.Sort(a);                                  //to sort
                //Array.Reverse(a);                                //to reverse
                //int[] b = new int[a.Length];
                //Array.Copy(a, b, a.Length);                             //array copy      => deep copy
                //int[] c = a.Distinct().ToArray();                          //array distinct
                //int[] d = (int[])a.Clone();                            //array clone   =>shallow copy
                //int[] e = new int[a.Length];
                //a.CopyTo(e, 0); ;                                //array copyto
                //Array.Clear(a, 1, 2);                    //array clear
                //Array.Resize(ref a, 23);              //array resize

                string a = "Hello Everyone";
                Console.WriteLine(a.Length);
                Console.WriteLine(a.IndexOf('e'));
                Console.WriteLine(a.LastIndexOf('e'));
                string b = a.Replace("llo", "kko");
                Console.WriteLine(b);
                Console.WriteLine(a.ToLower());
                Console.WriteLine(a.ToUpper());
                string c = a.Remove(12);
                Console.WriteLine(c);
                string id = "UNIQ100";
                string ch = id.Substring(0, 3);
                Console.WriteLine(ch);
                string di = id.Substring(3, 3);
                Console.WriteLine(di);
                Console.WriteLine(ch + " "+di);
                Console.WriteLine(id.Contains("100"));


                //int[] ar = { 12, 43, 10, 11, 65, 15, 20, 54, 30, 18, 5, 1, 100 };


                //int max = 0;
                //int secondmax = 0;

                //for(int i = 0; i < ar.Length; i++)
                //{
                //    if (ar[i] > max)
                //    {
                //        secondmax = max;
                //        max = ar[i];
                //    }
                //}
                //Console.WriteLine("Second Maximum value is : " + secondmax);

                //int min = int.MaxValue;
                //int secondMin = int.MaxValue;
                //for(int i = 0; i < ar.Length; i++)
                //{
                //    if( ar[i] < min )
                //    {
                //        secondMin= min;
                //        min= ar[i];
                //    }

                //}
                //Console.WriteLine("Second Minimum value is : " + secondMin);

                //int max = 0;
                //int secondmax = 0;
                //int thirdmax = 0;

                //for (int i = 0; i < ar.Length; i++)
                //{
                //    if (ar[i] > max)
                //    {
                //        thirdmax = max;
                //        secondmax = ar[i];
                //        max = ar[i];
                //    }
                //}
                //Console.WriteLine("Second Maximum value is : " + secondmax);




            }
        }
    }
}

