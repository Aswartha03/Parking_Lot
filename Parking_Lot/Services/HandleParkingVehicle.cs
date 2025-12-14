using System;
using System.Collections.Generic;
using Parking_Lot.Interfaces;
using Parking_Lot.Models;

namespace Parking_Lot.Services
{
	public static class HandleParkingVehicle
	{
		public static void ParkVehicle(List<IVehicle> vehicles, string type)
		{
			for (int i = 0; i < vehicles.Count; i++)
			{
				IVehicle vehicle = vehicles[i];
				if (!vehicle.IsVehicleParked && vehicle.VehicleType == type)
				{
					vehicle.ParkVehicle();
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
	}
}
