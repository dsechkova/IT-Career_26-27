using System;
using System.Collections.Generic;
using System.Text;

public class SubscriptionParkingSpot : ParkingSpot
{
    private string registrationPlate;
    public SubscriptionParkingSpot(int id, bool occupied, double price, string registrationPlate)
        : base(id, occupied, "subscription", price)
    {
        this.RegistrationPlate = registrationPlate;
    }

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

    public override bool ParkVehicle(string registrationPlate, int hoursParked, string type)
    {
        if (this.Occupied || this.RegistrationPlate != registrationPlate)
        {
            return false;
        }
        parkingIntervals.Add(new ParkingInterval(this, registrationPlate, hoursParked));
        this.Occupied = true;
        return true;
    }

    public override double CalculateTotal()
    {
        return 0;
    }
}

