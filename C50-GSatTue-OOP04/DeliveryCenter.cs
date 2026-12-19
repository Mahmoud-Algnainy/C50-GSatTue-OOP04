using System;
using System.Collections.Generic;

using System.Text;


namespace C50_GSatTue_OOP04
{
    internal class DeliveryCenter
    {
        private Shipment?[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment?[10];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i]?.TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public string CenterName { get; set; } = "";

     
        public Driver? Driver { get; set; }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]?.TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status\n");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is ITrackable trackable)
                    DeliveryReport.PrintShipment(trackable);
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================\n");

            bool isFirst = true;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    if (!isFirst)
                        Console.WriteLine("\n------------------------------------------\n");

                    shipments[i]!.PrintShipment();
                    isFirst = false;
                }
            }
            Console.WriteLine();
        }

    }
}
