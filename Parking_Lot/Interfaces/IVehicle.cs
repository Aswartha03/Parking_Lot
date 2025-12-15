

using Parking_Lot.Enums;

namespace Parking_Lot.Interfaces
{
    public interface IVehicle
    {
        public VehicleTypes VehicleType { get; set; }
		public int VehicleNumber { get; set; }
		public bool IsVehicleParked { get; set; } 

        public void DisplayVehicleDetails();

	}
}
