using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
public class Category
{
    private string name;
    private List<EventOffer> offers;

    public Category(string name)
    {
        this.Name = name;
        this.offers = new List<EventOffer>();
    }

    public string Name
    {
        get { return this.name; }
        private set
        {
            if (value.Length < 2 || value.Length > 40)
            {
                throw new ArgumentException($"Name should be between 2 and 40 characters!");
            }
            this.name = value;
        }
    }

    public void AddEventOffer(EventOffer offer)
    {
        offers.Add(offer);
    }

    public double AverageTicketPrice()
    {
        if (offers.Count == 0)
        {
            return 0;
        }
        return offers.Average(x => x.TicketPrice);
    }

    public List<EventOffer> GetOffersAboveDuration(int durationHours)
    {
        return offers
            .Where(a => a.DurationHours >= durationHours)
            .OrderByDescending(a => a.DurationHours)
            .ToList();
    }

    public List<EventOffer> GetOffersWithTicketPrice()
    {
        return offers
             .Where(a => a.TicketPrice != 0)
              .OrderBy(a => a.Organizer)
              .ToList();
    }

    public override string ToString()
    {
        
        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"Category {Name}");
        sb.AppendLine($"Total Offers: {offers.Count}");
        return sb.ToString().TrimEnd();

    }

}

