namespace C50_GSatTue_OOP04
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, decimal customsFee,
                                             string destinationCountry, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, customsFee, destinationCountry, destination)
        {
        }

        protected override string Title { get { return "Priority International Shipment"; } }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report (fast track)");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Destination   : {DestinationCountry}");
            Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
        }
    }
}