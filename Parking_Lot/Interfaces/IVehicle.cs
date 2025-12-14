using System;
using System.Collections.Generic;
using System.Text;

namespace Parking_Lot.Interfaces
{
    public interface IVehicle
    {
        public string VehicleType { get; set; }
		public int VehicleNumber { get; set; }
		public bool IsVehicleParked { get; set; } 

        public void ParkVehicle();

        public void UnParkVehicle();

        public void DisplayVehicleDetails();

	}
}
