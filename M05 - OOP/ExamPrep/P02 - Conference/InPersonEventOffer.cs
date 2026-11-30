using System;
using System.Collections.Generic;
using System.Text;

public class InPersonEventOffer : EventOffer
{
    private string city;

    public string City
    {
        get { return this.city; }
        private set
        {
            if (value.Length < 3 || value.Length > 30)
            {
                throw new ArgumentException($"City should be between 3 and 30 characters!");
            }
            this.city = value;
        }
    }

    public InPersonEventOffer(string eventTitle, string organizer, double ticketPrice, int durationHours, string city)
        : base(eventTitle, organizer, ticketPrice, durationHours)
    {
        this.City = city;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine(base.ToString());
        sb.AppendLine($"City: {City}");
        return sb.ToString().TrimEnd();

    }

}

