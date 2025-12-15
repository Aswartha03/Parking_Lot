using Parking_Lot.Enums;
using Parking_Lot.Interfaces;

namespace Parking_Lot.Models
{
    public class Vehicle : IVehicle
    {
        public VehicleTypes VehicleType { get; set; }
        public int VehicleNumber { get; set; }
        public bool IsVehicleParked { get; set; }
        public Vehicle(VehicleTypes vehicleType, int vehicleNumber)
        {
            VehicleType = vehicleType;
            VehicleNumber = vehicleNumber;
		}

        public void DisplayVehicleDetails()
        {
            VehicleStatus status = IsVehicleParked ? VehicleStatus.Parked : VehicleStatus.NotParked;
			string vehicleDetails = $"Vehicle Type: {VehicleType} , Vehicle Number : {VehicleNumber} , Is Vehicle Parked : {status}";
            Console.WriteLine($"Vehicle Details : {vehicleDetails}");
		}

	}
}
