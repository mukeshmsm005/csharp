using Abstractionn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstactionn
{
    //public abstract class BookVehicle
    //{
    //    public string VehicleName;
    //    public BookVehicle(string VechileName)
    //    {
    //        this.VehicleName = VehicleName;
    //        Console.WriteLine($"Your Selected Vehicle {VehicleName}");
    //    }

    //    public string BookVehicle(string VechileName)
    //    {
    //        this.VehicleName = VehicleName;
    //        Console.WriteLine($"Your Selected Vehicle {VehicleName}");
    //    }

    //    public abstract void SelectedVehicle(string pickpoint, string destination);


    //}
    //public class Car : BookVehicle
    //{
    //    public Car(string vehicleName) : base(vehicleName)
    //    {

    //    }

    //    public override void SelectedVehicle(string pickpoint, string destination)
    //    {
    //        Console.WriteLine($"your {pickpoint} to your {destination} your selected vechile Car");
    //        Console.WriteLine("Your Estimated Time to Reach is 30 min..");
    //    }
    //}

    //public class Bike : BookVehicle
    //{
    //    public Bike(string vehicleName) : base(vehicleName)
    //    {

    //    }

    //    public override void SelectedVehicle(string pickpoint, string destination)
    //    {
    //        Console.WriteLine($"your {pickpoint} to your {destination} your selected vechile Bike");
    //        Console.WriteLine("Your Estimated Time to Reach is 40 min..");
    //    }
    //}

    //public class Van : BookVehicle
    //{
    //    public Van(string vehicleName) : base(vehicleName)
    //    {

    //    }

    //    public override void SelectedVehicle(string pickpoint, string destination)
    //    {
    //        Console.WriteLine($"your {pickpoint} to your {destination} your selected vechile Van");
    //        Console.WriteLine("Your Estimated Time to Reach is 60 min..");
    //    }

    //}
    internal class Transport
    {
        static void Main()
        {
            //    BookVehicle C = new Car("Car");

            //    C.SelectedVehicle("T-nagar", "chennai");

            //    BookVehicle b = new Bike("Bike");

            //    b.SelectedVehicle("Tambaram", "Central");

            //    BookVehicle v = new Van("Van");
            //    v.SelectedVehicle("Ashok pillar", "Gundy");
            //}

            Class1 c = new Class1();
            c.Material(1, "hello");
            Console.WriteLine(c.Material("hi", 2));
        }

    }
}
