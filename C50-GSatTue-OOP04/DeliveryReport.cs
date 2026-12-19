using System.Globalization;

namespace C50_GSatTue_OOP04
{
    internal static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine($"{shipment.GetTrackingStatus()}\n");
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment is Shipment s ? s.ShipmentType : "Unknown Shipment";
            string cost = shipment.CalculateInsurance().ToString("F2", CultureInfo.InvariantCulture);
            Console.WriteLine($"{name} Insurance : {cost} EGP\n");
        }
    }
}