
using ParkingLot.Core.Enums;

namespace ParkingLot.Core.Interfaces
{
    public interface IVehicleService
    { 
        // Method to count total vehicles parked in the parking lot
        public int TotalVehiclesInParkingLot(List<IVehicle> vehicles);
        // Method to add vehicles to the parking lot
        public void AddVehicleToParkingLot(int twoWheelers, int fourWheelers, int heavyVehicles, List<IVehicle> vehicles);
        // Method to park a vehicle in the parking lot
        public void ParkVehicle(List<IVehicle> vehicles, VehicleTypes type);
        // Method to unpark the vehicle
        public void UnParkVehicle(List<IVehicle> vehicles);
    }
}
