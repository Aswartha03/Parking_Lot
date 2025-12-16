using ParkingLot.Core.Enums;
using ParkingLot.Core.Interfaces;

namespace ParkingLot.Core.Models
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
