using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session01
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        public Shipment(string trackingCode)
        {
            description = "Unknown";
            weight = 1;
            DeliveryFee = 50;
            destination = default;
            bool valid = string.IsNullOrWhiteSpace(trackingCode) ? false : true;
            this.trackingCode = trackingCode;
            while (!valid)
            {
                Console.WriteLine("Enter tracking Code: ");
                this.trackingCode = Console.ReadLine();
                valid = string.IsNullOrWhiteSpace(this.trackingCode) ? false : true;
            } 

        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress deliveryAddress)
        {
            bool valid = string.IsNullOrWhiteSpace(trackingCode) ? false : true;
            this.trackingCode = trackingCode;
            while (!valid)
            {
                Console.WriteLine("Enter tracking Code: ");
                this.trackingCode = Console.ReadLine();
                valid = string.IsNullOrWhiteSpace(this.trackingCode) ? false : true;
            }
            this.description = description;
            valid = string.IsNullOrWhiteSpace(description) ? false : true;
            while (!valid)
            {
                Console.WriteLine("Enter description: ");
                this.description = Console.ReadLine();
                valid = string.IsNullOrWhiteSpace(this.description) ? false : true;
            }
            valid = weight <= 0 ? false : true;
            this.weight= weight;
            while (!valid)
            {
                Console.WriteLine("Enter weight: ");
                valid = int.TryParse(Console.ReadLine(),out int value);
                this.weight = value;
                valid = this.weight > 0 ? true : false;
            }
            valid = deliveryFee <= 0 ? false : true;
            this.deliveryFee = deliveryFee;
            while (!valid)
            {
                Console.WriteLine("Enter deliveryFee: ");
                valid = int.TryParse(Console.ReadLine(), out int value);
                this.deliveryFee = value;
                valid = this.deliveryFee > 0 ? true : false;
            }
            this.destination = deliveryAddress;
        }

        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description

        {
            get { return description; }
            set
            {
                description = !String.IsNullOrWhiteSpace(value) ? value : description;
            }
        }
        public decimal Weight

        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }
        public decimal DeliveryFee

        {
            get { return deliveryFee; }
            private set{}
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }
        public  decimal EstimatedCost
        {
            get { return deliveryFee + (weight *5); }
            
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            deliveryFee= newFee > 0 ? newFee : deliveryFee;
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {trackingCode}, " +
                $"Delivery Fee: {deliveryFee}, Description: {description}, Weight: {weight}," +
                $" Destination: {destination.GetFullAddress()}, EstimatedCost: {EstimatedCost}");
        }

    }
}
