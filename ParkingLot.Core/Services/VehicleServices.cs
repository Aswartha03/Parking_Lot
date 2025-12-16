using ParkingLot.Core.Enums;
using ParkingLot.Core.Interfaces;
using ParkingLot.Core.Models;

namespace ParkingLot.Core.Services
{
    public class VehicleServices  : IVehicleService
    {
		// Method to count total vehicles parked in the parking lot
		public  int TotalVehiclesInParkingLot(List<IVehicle> vehicles)
		{
			int total = vehicles.Count(v => v.IsVehicleParked);
			return total;
		}
		// Method to add vehicles to the parking lot
		public  void AddVehicleToParkingLot(int twoWheelers, int fourWheelers, int heavyVehicles, List<IVehicle> vehicles)
		{
			int vehicleNumber = 1;
			// Adding Two-Wheeler Vehicles
			while (vehicleNumber <= twoWheelers)
			{
				IVehicle twoWheeler = new Vehicle(VehicleTypes.TwoWheeler, vehicleNumber);
				vehicles.Add(twoWheeler);
				vehicleNumber++;
			}
			// Adding Four-Wheeler Vehicles
			vehicleNumber = 1;
			while (vehicleNumber <= fourWheelers)
			{
				IVehicle fourWheeler = new Vehicle(VehicleTypes.FourWheeler, vehicleNumber);
				vehicles.Add(fourWheeler);
				vehicleNumber++;
			}
			// Adding Heavy Vehicles
			vehicleNumber = 1;
			while (vehicleNumber <= heavyVehicles)
			{
				IVehicle heavyVehicle = new Vehicle(VehicleTypes.HeavyVehicle, vehicleNumber);
				vehicles.Add(heavyVehicle);
				vehicleNumber++;
			}
		}

		// Method to park a vehicle in the parking lot 
		public  void ParkVehicle(List<IVehicle> vehicles, VehicleTypes type)
		{
			for (int i = 0; i < vehicles.Count; i++)
			{ 
				IVehicle vehicle = vehicles[i];
				if (!vehicle.IsVehicleParked && vehicle.VehicleType == type)
				{
					vehicle.IsVehicleParked = true;
					int slotNumber = i + 1;
					// Generating Ticket
					ParkingLotTicket ticket = new ParkingLotTicket(
						vehicle.VehicleNumber,
						slotNumber,
						DateTime.Now
					);
					ticket.DisplayTicketDetails();
					return;
				}
			}
			Console.WriteLine($"No available {type} slots in the parking lot.");
		}

		// Method to unpark a vehicle from the parking lot
		public void UnParkVehicle(List<IVehicle> vehicles)
		{
			Console.WriteLine("Enter The Vehicle Slot Number To UnPark :");
			int vehicleSlotNumber = Convert.ToInt32(Console.ReadLine());
			for (int i = 0; i < vehicles.Count; i++)
			{
				IVehicle vehicle = vehicles[i];
				if (i + 1 == vehicleSlotNumber && vehicle.IsVehicleParked)
				{
					vehicle.IsVehicleParked =false;
					Console.WriteLine($"{vehicle.VehicleType} Vehicle  with vehicle number {vehicle.VehicleNumber} is Unparked");
					return;
				}
			}
			Console.WriteLine("Vehicle is Not found to unpark");
		}
	}
}
