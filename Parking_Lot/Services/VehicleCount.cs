using System;
using System.Collections.Generic;
using System.Text;
using Parking_Lot.Interfaces;

namespace Parking_Lot.Services
{
    static public  class VehicleCount
    {
        public static int CalculateTotalVehiclesInParkingLot(List<IVehicle> vehicles)
        {
            int total = vehicles.Count(v => v.IsVehicleParked);
            return total;
		}
	}
}
