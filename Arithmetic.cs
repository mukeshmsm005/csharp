public class Program
 {
     
     int password = 1234;
     public static void Addition()
     {
        
         Console.Write("Enter Your First Number: ");
         int num1 = int.Parse(Console.ReadLine());

         Console.Write("Enter Your Second Number: ");
         int num2 = int.Parse(Console.ReadLine());

         int add = num1 + num2;
         Console.Write("Enter your password: ");
         int pass = int.Parse(Console.ReadLine());
        
         if(pass==1234)
         {
             Console.WriteLine($"The addition of value = {add}");
         }
         else
         {
             Console.WriteLine("Incorrect Password");
         }
        
     }
     public void Subraction()
     {
         

         Console.Write("Enter Your First Number: ");
         int num1 = int.Parse(Console.ReadLine());

         Console.Write("Enter Your Second Number: ");
         int num2 = int.Parse(Console.ReadLine());

         int sub = num1 - num2;

         Console.Write("Enter your password: ");
         int pass = int.Parse(Console.ReadLine());

         if (pass ==password)
         {
             Console.WriteLine($"The subraction of value = {sub}");
         }
         else
         {
             Console.WriteLine("Incorrect Password");
         }

           
     }
     public void Multiplication()
     {
         

         Console.Write("Enter Your First Number: ");
         int num1 = int.Parse(Console.ReadLine());

         Console.Write("Enter Your Second Number: ");
         int num2 = int.Parse(Console.ReadLine());

         int mul = num1 * num2;

         Console.Write("Enter your password: ");
         int pass = int.Parse(Console.ReadLine());

         if (pass == password)
         {
             Console.WriteLine($"The multiplication of value = {mul}");
         }
         else
         {
             Console.WriteLine("Incorrect Password");
         }

         
     }
     public static void Division()
     {
         

         Console.Write("Enter Your First Number: ");
         int num1 = int.Parse(Console.ReadLine());

         Console.Write("Enter Your Second Number: ");
         int num2 = int.Parse(Console.ReadLine());

         int div = num1 / num2;

         Console.Write("Enter your password: ");
         int pass = int.Parse(Console.ReadLine());

         if (pass == 1234)
         {
             Console.WriteLine($"The division of value = {div}");
         }
         else
         {
             Console.WriteLine("Incorrect Password");
         }

     }

     public static void Exit()
     {
         return;
     }

     static void Main(string[] args)
     {
         

         while(true)
         {
             Console.WriteLine("What I do now ?");

             Console.WriteLine("1. Addition \n 2. Subraction \n 3. Multiplication \n 4. Division \n 5. Modules");

             Console.WriteLine("---------------------------------------------------------------------------------");

             Console.Write("Enter your option : ");
             int option = int.Parse(Console.ReadLine());

             switch (option)
             {
                 case 1:
                     {
                         Addition();
                     }
                     break;
                 case 2:
                     {
                         Program obj = new Program();
                         obj.Subraction();
                     }
                     break;
                 case 3:
                     {
                         Program obj = new Program();
                         obj.Multiplication();
                     }
                     break;
                 case 4:
                     {
                         Division();
                     }
                     break;
                 case 5:
                     {
                         Exit();
                     }
                     break;

             }
         }

     }
 }