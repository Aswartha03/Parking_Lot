using ParkingLot.Core.Enums;
using ParkingLot.Core.Interfaces;
using ParkingLot.Core.Services;
using ParkingLot.Core.Utils;

namespace ParkingLot.App
{
	internal class Program
	{ 
		static void Main(string[] args) 
		// Issue : without public keyword how , main method is accessible directly ?
		// Reason: In C#, the Main method can be declared as private, protected, internal, or public.
				// The runtime does not require the Main method to be public; it can access it regardless of its access modifier.
		{
			List<IVehicle> vehicles = new List<IVehicle>();
			Console.WriteLine("\t********** Welcome to Parking Lot Management System **********\n");
			// Add your parking lot Vehicles and here 
			Console.Write("Enter Number of Two - Wheeler Vehicles to Park : ");
			int twoWheelerCount = Convert.ToInt32(Console.ReadLine());
			Console.Write("Enter Number of Four - Wheeler Vehicles to Park : ");
			int fourWheelerCount = Convert.ToInt32(Console.ReadLine());
			Console.Write("Enter Number of Heavy Vehicles to Park : ");
			int heavyVehicleCount = Convert.ToInt32(Console.ReadLine());
			// create vehicle service object
			VehicleServices vehicleServices = new VehicleServices(); 
			// initialize the parking lot with vehicles 
			vehicleServices.AddVehicleToParkingLot(twoWheelerCount, fourWheelerCount, heavyVehicleCount, vehicles);
			int totalVehicles = twoWheelerCount + fourWheelerCount + heavyVehicleCount;
			// calculate the parked vehicles in parking lot
			int choice = 0;
			do
			{
				Console.WriteLine("\n********** Parking Lot Menu **********\n");
				int numberOfVehiclesInParkingLot = vehicleServices.TotalVehiclesInParkingLot(vehicles);
				int numberOfAvailableSlotsInParkingLot = totalVehicles - numberOfVehiclesInParkingLot;
				Console.WriteLine($"Vehicles In Parking Lot : {numberOfVehiclesInParkingLot}");
				Console.WriteLine($"Available Slots In Parking Lot : {numberOfAvailableSlotsInParkingLot} \n");
				Console.WriteLine($" 1. {Menu.TwoWheeler}");
				Console.WriteLine($" 2. {Menu.FourWheeler}");
				Console.WriteLine($" 3. {Menu.HeavyVehicle}");
				Console.WriteLine($" 4. {Menu.UnParkVehicle}");
				Console.WriteLine($" 5. {Menu.Exit}");
				Console.Write("Enter Your Choice to Park : ");
				choice = Convert.ToInt32(Console.ReadLine());
				// using the Choice extentions
				choice.ProcessChoice(vehicles);
			}
			while (choice != 5);
		}
	}
}