using ParkingLot.Core.Enums;
using ParkingLot.Core.Interfaces;
using ParkingLot.Core.Services;

namespace ParkingLot.Core.Utils
{
    public static  class AppExtentions
    {
        public static void ProcessChoice(this int choice , List<IVehicle> vehicles)
        {
			VehicleServices vehicleServices = new VehicleServices();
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
    }
}
