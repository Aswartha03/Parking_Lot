using System;
using System.Collections.Generic;
using System.Text;
using Parking_Lot.Interfaces;

namespace Parking_Lot.Services
{
    static public  class HandleUnparkingVehicle
    {
        public static  void UnParkvehicle(List<IVehicle> vehicles)
        {
            Console.WriteLine("Enter The Vehicle Slot Number :");
            int vehicleSlotNumber = Convert.ToInt32(Console.ReadLine());

            for(int i = 0;i < vehicles.Count ; i++)
            {
                IVehicle vehicle = vehicles[i];
                if (i+1 == vehicleSlotNumber && vehicle.IsVehicleParked) {
                    vehicle.UnParkVehicle();
                    Console.WriteLine($"{vehicle.VehicleType} Vehicle  with {vehicle.VehicleNumber} vehicle number is Unparked");
                    return;
                }
            }

            Console.WriteLine("Vehicle is Not found to unpark");
        }
    }
}
