using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class ParkingController
{
    private readonly Dictionary<int, ParkingSpot> parkingSpots;

    public ParkingController()
    {
        this.parkingSpots = new Dictionary<int, ParkingSpot>();
    }

    public string CreateParkingSpot(List<string> args)
    {
        int id = int.Parse(args[0]);
        bool occupied = bool.Parse(args[1]);
        string type = args[2];
        double price = double.Parse(args[3]);

        if (parkingSpots.ContainsKey(id))
        {
            return $"Parking spot {id} is already registered!";
        }

        try
        {
            ParkingSpot spot = null;

            if (type == "car")
            {
                spot = new CarParkingSpot(id, occupied, price);
            }
            else if (type == "bus")
            {
                spot = new BusParkingSpot(id, occupied, price);
            }
            else if (type == "subscription")
            {
                string registrationPlate = args[4];
                spot = new SubscriptionParkingSpot(id, occupied, price, registrationPlate);
            }
            else
            {
                return "Unable to create parking spot!";
            }

            parkingSpots.Add(id, spot);
            return $"Parking spot {spot.Id} was successfully registered in the system!";
        }
        catch (ArgumentException)
        {
            return "Unable to create parking spot!";
        }
    }

    public string ParkVehicle(List<string> args)
    {
        int parkingSpotId = int.Parse(args[0]);
        string registrationPlate = args[1];
        int hoursParked = int.Parse(args[2]);
        string type = args[3];

        if (!parkingSpots.ContainsKey(parkingSpotId))
        {
            return $"Parking spot {parkingSpotId} not found!";
        }

        bool isParked = parkingSpots[parkingSpotId].ParkVehicle(registrationPlate, hoursParked, type);

        if (isParked)
        {
            return $"Vehicle {registrationPlate} parked at {parkingSpotId} for {hoursParked} hours.";
        }

        return $"Vehicle {registrationPlate} can't park at {parkingSpotId}.";
    }

    public string FreeParkingSpot(List<string> args)
    {
        int parkingSpotId = int.Parse(args[0]);

        if (!parkingSpots.ContainsKey(parkingSpotId))
        {
            return $"Parking spot {parkingSpotId} not found!";
        }

        parkingSpots[parkingSpotId].Occupied = false;
        return $"Parking spot {parkingSpotId} is now free!";
    }

    public string GetParkingSpotById(List<string> args)
    {
        int parkingSpotId = int.Parse(args[0]);

        if (!parkingSpots.ContainsKey(parkingSpotId))
        {
            return $"Parking spot {parkingSpotId} not found!";
        }

        return parkingSpots[parkingSpotId].ToString();
    }

    public string GetParkingIntervalsByParkingSpotIdAndRegistrationPlate(List<string> args)
    {
        int parkingSpotId = int.Parse(args[0]);
        string registrationPlate = args[1];

        if (!parkingSpots.ContainsKey(parkingSpotId))
        {
            return $"Parking spot {parkingSpotId} not found!";
        }

        List<ParkingInterval> intervals = parkingSpots[parkingSpotId]
            .GetAllParkingIntervalsByRegistrationPlate(registrationPlate);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Parking intervals for parking spot {parkingSpotId}:");

        foreach (var interval in intervals)
        {
            sb.AppendLine(interval.ToString());
        }

        return sb.ToString().TrimEnd();
    }

    public string CalculateTotal(List<string> args)
    {
        double total = parkingSpots.Values.Sum(s => s.CalculateTotal());
        return $"Total revenue from the parking: {total:f2} BGN";
    }
}