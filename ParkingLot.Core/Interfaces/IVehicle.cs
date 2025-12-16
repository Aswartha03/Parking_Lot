

using ParkingLot.Core.Enums;

namespace ParkingLot.Core.Interfaces
{
    public interface IVehicle
    {
        public VehicleTypes VehicleType { get; set; }
		public int VehicleNumber { get; set; }
		public bool IsVehicleParked { get; set; } 

        public void DisplayVehicleDetails();

	}
}
