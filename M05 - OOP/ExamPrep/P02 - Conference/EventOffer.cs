using System;
using System.Collections.Generic;
using System.Text;


public abstract class EventOffer
{
    private string eventTitle;
    private string organizer;
    private double ticketPrice;
    private int durationHours;

    protected EventOffer(string eventTitle, string organizer, double ticketPrice, int durationHours)
    {
        this.EventTitle = eventTitle;
        this.Organizer = organizer;
        this.TicketPrice = ticketPrice;
        this.DurationHours = durationHours;
    }

    public string EventTitle
    {
        get { return this.eventTitle; }
        private set
        {
            if (value.Length < 3 || value.Length > 30)
            {
                throw new ArgumentException($"Event title should be between 3 and 30 characters!");
            }
            eventTitle = value;
        }
    }

    public string Organizer
    {
        get { return this.organizer; }
        private set
        {
            if (value.Length < 3 || value.Length > 30)
            {
                throw new ArgumentException($"Organizer should be between 3 and 30 characters!");
            }
            organizer = value;

        }
    }
    public double TicketPrice
    {
        get { return this.ticketPrice; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException($"Ticket price should be 0 or positive!");
            }
            ticketPrice = value;

        }
    }

    public int DurationHours
    {
        get { return this.durationHours; }
        private set
        {
            if (value < 10 || value > 50)
            {
                throw new ArgumentException($"Duration hours should be between 10 and 50!");
            }
            durationHours = value;
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"Event Title: {EventTitle}");
        sb.AppendLine($"Organizer: {Organizer}");
        sb.AppendLine($"Ticket Price: {TicketPrice:f2} BGN");
        sb.AppendLine($"Duration: {DurationHours} hours");
        return sb.ToString().TrimEnd();

    }



}

