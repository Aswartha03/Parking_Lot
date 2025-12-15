using Parking_Lot.Enums;
using Parking_Lot.Interfaces;
using Parking_Lot.Services;

namespace Parking_Lot
{
	internal class Program
	{
		static void Main(string[] args)
		{
			List<IVehicle> vehicles = new List<IVehicle>();
			Console.WriteLine("Welcome to the Parking Lot Management System \n");
			// Add your parking lot Vehicles and here 
			Console.Write("Enter Number of Two-Wheeler Vehicles to Park : ");
			int twoWheelerCount = Convert.ToInt32(Console.ReadLine());
			Console.Write("Enter Number of Four-Wheeler Vehicles to Park : ");
			int fourWheelerCount = Convert.ToInt32(Console.ReadLine());
			Console.Write("Enter Number of Heavy Vehicles to Park : ");
			int heavyVehicleCount = Convert.ToInt32(Console.ReadLine());
			// initialize the parking lot with vehicles
			VehicleServices vehicleServices = new VehicleServices();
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
				Console.WriteLine($" 3 . {Menu.HeavyVehicle}");
				Console.WriteLine($" 4. {Menu.UnParkVehicle}");
				Console.WriteLine($" 5 . {Menu.Exit}");
				Console.Write("Enter Your Choice to Park :");
				choice = Convert.ToInt32(Console.ReadLine());
				switch (choice)
				{
					case 1:
						// Parking the two - wheeler vehicle and giving the ticket or message if not possible 
						vehicleServices.ParkVehicle(vehicles, VehicleTypes.TwoWheeler);
						break;

					case 2:
						// Parking the three - wheeler vehicle and giving the ticket or message if not possible
						vehicleServices.ParkVehicle(vehicles, VehicleTypes.FourWheeler);
						break;

					case 3:
						// Parking the four - wheeler vehicle and giving the ticket or message if not possible
						vehicleServices.ParkVehicle(vehicles, VehicleTypes.HeavyVehicle);
						break;

					case 4:
						// handle the un parking the vehicle
						vehicleServices.UnParkVehicle(vehicles);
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