using System;
using System.Collections.Generic;
using System.Text;
using Parking_Lot.Constants;
using Parking_Lot.Interfaces;

namespace Parking_Lot.Models
{
    internal class TwoWheeler : IVehicle
	{

        public string VehicleType { get; set; } = VehicleNames.TwoWheeler;
		public int VehicleNumber { get; set; }
		public bool IsVehicleParked { get; set; } 
		public TwoWheeler(int vehicleNumber)
		{
			VehicleNumber = vehicleNumber;
		}
		public void ParkVehicle()
		{
			IsVehicleParked = true;
			Console.WriteLine($"Two-Wheeler Vehicle {VehicleNumber} is Parked.");
		}

		public void UnParkVehicle()
		{
			IsVehicleParked = false;
			Console.WriteLine($"Two-Wheeler Vehicle {VehicleNumber} is UnParked.");
		}

		public void DisplayVehicleDetails()
		{
			string status = IsVehicleParked ? "Parked" : "Not Parked";
			string vehicleDetails = $"Vehicle Type: {VehicleType} , Vehicle Number : {VehicleNumber} , Is Vehicle Parked : {status}";
			Console.WriteLine($"Vehicle Details : {vehicleDetails}");
		}

	}

   
}
