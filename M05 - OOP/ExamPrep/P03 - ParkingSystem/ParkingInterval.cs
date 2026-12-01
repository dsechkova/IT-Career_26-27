using System;
using System.Collections.Generic;
using System.Text;


    public class ParkingInterval
    {
        private ParkingSpot parkingSpot;
        private string registrationPlate;
        private int hoursParked;

        private double revenue;

        public ParkingInterval(ParkingSpot parkingSpot, string registrationPlate, int hoursParked)
        {
            ParkingSpot = parkingSpot;
            RegistrationPlate = registrationPlate;
            HoursParked = hoursParked;
        }

        public ParkingSpot ParkingSpot { get; set; }

        public string RegistrationPlate
        {
            get { return registrationPlate; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException($"Registration plate can’t be null or empty!");
                }
                registrationPlate = value;
            }
        }

        public int HoursParked
        {
            get { return hoursParked; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException($"Hours parked can’t be zero or negative!");
                }
                hoursParked = value;
            }
        }

        public double Revenue
        {
            get
            {
                if (ParkingSpot.Type == "subscription")
                {
                    return 0;
                }
                return ParkingSpot.Price * HoursParked;
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"> Parking Spot #{ParkingSpot.Id}");
            sb.AppendLine($"> RegistrationPlate: {RegistrationPlate}");
            sb.AppendLine($"> HoursParked: {HoursParked}");
            sb.AppendLine($"> Revenue: {Revenue:f2} BGN");
            return sb.ToString().TrimEnd();

        }
    }

