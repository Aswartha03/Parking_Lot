using Parking_Lot.Constants;
using Parking_Lot.Interfaces;
using Parking_Lot.Services;

namespace Parking_Lot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List< IVehicle> vehicles = new List< IVehicle>(); 

            Console.WriteLine("Welcome to the Parking Lot Management System \n");

            // Add your parking lot Vehicles and here 

            Console.WriteLine("Enter Number of Two-Wheeler Vehicles to Park : ");
            int twoWheelerCount = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Number of Four-Wheeler Vehicles to Park : ");
            int fourWheelerCount = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Number of Heavy Vehicles to Park : ");
            int heavyVehicleCount = Convert.ToInt32(Console.ReadLine());

            AddVehicles.AddVehicleToParkingLot(twoWheelerCount, fourWheelerCount, heavyVehicleCount, vehicles);

            int totalVehicles = twoWheelerCount + fourWheelerCount + heavyVehicleCount;
            // calculate the parked vehicles in parking lot


            int choice=0;
            do
            {
                int numberOfVehiclesInParkingLot = VehicleCount.CalculateTotalVehiclesInParkingLot(vehicles);
				int numberOfAvailableSlotsInParkingLot = totalVehicles - numberOfVehiclesInParkingLot;

                Console.WriteLine($"Vehicles Parked : {numberOfVehiclesInParkingLot}");
                Console.WriteLine($"Available Slots : {numberOfAvailableSlotsInParkingLot} \n");

                Console.WriteLine("1 . Two-Wheeler Vehicle ");
                Console.WriteLine("2 . Four-Wheeler Vehicle");
                Console.WriteLine("3 . Heavy Vehicle");
                Console.WriteLine("4 . Un Park Vehicle");
                Console.WriteLine("5 . Exit \n");

                Console.Write("Enter Your Choice to Park :");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        // Parking the two - wheeler vehicle and giving the ticket or message if not possible 
                        HandleParkingVehicle.ParkVehicle(vehicles, VehicleNames.TwoWheeler);
                        break;
                 
                    case 2:
                        // Parking the three - wheeler vehicle and giving the ticket or message if not possible
                        HandleParkingVehicle.ParkVehicle(vehicles, VehicleNames.FourWheeler);
                        break;

                    case 3:
                        // Parking the four - wheeler vehicle and giving the ticket or message if not possible
                        HandleParkingVehicle.ParkVehicle(vehicles, VehicleNames.HeavyVehicle);
                        break;

                    case 4:
                        // handle the un parking the vehicle
                        HandleUnparkingVehicle.UnParkvehicle(vehicles);
                        break;

                    case 5:
                        Console.WriteLine("Exiting The Program");
                        break;
                    default:
                        Console.WriteLine("Invalid Case");
                        break; 
                }
            }
            while (choice != 5);
        }
	}
}
