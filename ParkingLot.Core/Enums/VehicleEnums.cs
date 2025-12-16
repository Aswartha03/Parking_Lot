
using System.ComponentModel;

namespace ParkingLot.Core.Enums
{
    public enum VehicleTypes
    {
		// Description attribute :  to provide a human - readable string for the enum value
		[Description("Two Wheeler")]
        TwoWheeler,

        [Description("Four Wheeler")] 
        FourWheeler,

        [Description("Heavy Vehicle")]
        HeavyVehicle
    }

    public enum VehicleStatus
    {
        [Description("Parked")]
		Parked,

        [Description("Not Parked")]
        NotParked
    }

    public enum Menu 
    {
        [Description("1. Two Wheeler Vehicle")]
        TwoWheeler ,

        [Description("2. Four Wheeler Vehicle")]
		FourWheeler,

        [Description("3. Heavy Vehicle")]
		HeavyVehicle,

        [Description("4. UnPark Vehicle")]
		UnParkVehicle,

        [Description("5. Exit")]
		Exit
    }
}
