using System;
using System.Collections.Generic;
using System.Text;

namespace Parking_Lot.Models
{
    public class ParkingLotTicket
    {  
        public int VehicleNumber { get; set; } 

        public int VechicleSlotNumber { get; set; }

        public DateTime EntryTime { get; set; }

        public DateTime ExitTime { get; set; } 

        public ParkingLotTicket(int vehicleNumber, int vechicleSlotNumber, DateTime entryTime)
        {
            VehicleNumber = vehicleNumber;
            VechicleSlotNumber = vechicleSlotNumber;
            EntryTime = entryTime;
            ExitTime = EntryTime.AddDays(1);
		}
        public void DisplayTicketDetails()
        {
            string ticketDetails = $"Vehicle Number: {VehicleNumber} , Vehicle Slot Number : {VechicleSlotNumber} , Entry Time : {EntryTime} and Exit time : {ExitTime}";
            Console.WriteLine($"Ticket Details : { ticketDetails}");
		}
	}
}
