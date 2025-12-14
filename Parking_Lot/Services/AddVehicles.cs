using System;
using System.Collections.Generic;
using System.Text;
using Parking_Lot.Interfaces;
using Parking_Lot.Models;

namespace Parking_Lot.Services
{
    public static class AddVehicles
    {
        public static void AddVehicleToParkingLot(int tows, int fours, int heavy, List<IVehicle> vehicles)
        {
            int vehicleNumber = 1;
            // Adding Two-Wheeler Vehicles
            while (vehicleNumber <= tows)
            {
                IVehicle twoWheeler = new TwoWheeler(vehicleNumber);
                vehicles.Add(twoWheeler);
                vehicleNumber++;
            }

            // Adding Four-Wheeler Vehicles
            vehicleNumber = 1;
            while (vehicleNumber <= fours)
            {
                IVehicle fourWheeler = new FourWheeler(vehicleNumber);
                vehicles.Add(fourWheeler);
                vehicleNumber++;
            }

            // Adding Heavy Vehicles
            vehicleNumber = 1;
            while (vehicleNumber <= heavy)
            {
                IVehicle heavyVehicle = new HeavyVehicle(vehicleNumber);
                vehicles.Add(heavyVehicle);
                vehicleNumber++;
            }

        }
    }
}
