using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public abstract class ParkingSpot
{
    private int id;
    private bool occupied;
    private string type;
    private double price;
    protected List<ParkingInterval> parkingIntervals;
    public ParkingSpot(int id, bool occupied, string type, double price)
    {
        Id = id;
        Occupied = occupied;
        Type = type;
        Price = price;
        parkingIntervals = new List<ParkingInterval>();
    }

    public int Id { get; private set; }

    public bool Occupied { get; set; }
    public string Type { get; private set; }
    public double Price
    {
        get { return this.price; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException($"Parking price cannot be less or equal to 0!");
            }
            price = value;

        }
    }

    public virtual bool ParkVehicle(string registrationPlate, int hoursParked, string type)
    {
        if (this.Occupied || this.Type != type)
        {
            return false;
        }
        parkingIntervals.Add(new ParkingInterval(this, registrationPlate, hoursParked));
        this.Occupied = true;
        return true;
    }
    public List<ParkingInterval> GetAllParkingIntervalsByRegistrationPlate(string registrationPlate)
    {
        return parkingIntervals.Where(p => p.RegistrationPlate == registrationPlate).ToList();
    }
    public virtual double CalculateTotal() 
    {
        return parkingIntervals.Sum(x => x.Revenue);
    }


    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"> Parking Spot #{Id}");
        sb.AppendLine($"> Occupied: {Occupied}");
        sb.AppendLine($"> Type: {Type}");
        sb.AppendLine($"> Price per hour: {Price:f2} BGN");
        return sb.ToString().TrimEnd();

    }

}

