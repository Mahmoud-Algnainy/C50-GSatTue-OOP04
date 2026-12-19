using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry = "";
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set { if (!string.IsNullOrWhiteSpace(value)) destinationCountry = value; }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set { if (value >= 0) customsFee = value; }
        }

        protected override string Title { get { return "International Shipment"; } }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"{Title}\n");
            Console.WriteLine($"{"Tracking Code",-20}: {TrackingCode}");
            Console.WriteLine($"{"Destination Country",-20}: {DestinationCountry}");
            Console.WriteLine($"{"Estimated Cost",-20}: {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Destination   : {DestinationCountry}");
            Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, decimal customsFee, string destinationCountry,
                                     DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
    }
}