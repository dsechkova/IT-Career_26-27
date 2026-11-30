using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Linq;


public class Controller
{
    private Dictionary<string, Category> categories;

    public Controller()
    {
        this.categories = new Dictionary<string, Category>();
    }

    public string AddCategory(List<string> args)
    {
        string category = args[0];

        Category category1 = new Category(category);
        categories.Add(category, category1);

        return $"Created Category {category1.Name}!";

    }
    public string AddEventOffer(List<string> args)
    {
        string name = args[0];
        string eventTitle = args[1];
        string organizer = args[2];
        double ticketPrice = double.Parse(args[3]);
        int durationHours = int.Parse(args[4]);
        string type = args[5];

        EventOffer offer = null;

        if (type == "inperson")
        {
            string city = args[6];
            offer = new InPersonEventOffer(eventTitle, organizer, ticketPrice, durationHours, city);
        }
        else if (type == "virtual")
        {
            bool fullyVirtual = bool.Parse(args[6]);
            offer = new VirtualEventOffer(eventTitle, organizer, ticketPrice, durationHours, fullyVirtual);
        }

        categories[name].AddEventOffer(offer);
        return ($"Created EventOffer {eventTitle} in Category {name}!");


    }
    public string GetAverageTicketPrice(List<string> args)
    {
        string name = args[0];

        double averagePrice = categories[name].AverageTicketPrice();
        return ($"The average ticket price is: {averagePrice:f2} BGN");
    }
    public string GetOffersAboveDuration(List<string> args)
    {
        string name = args[0];
        int duration = int.Parse(args[1]);

        List<EventOffer> offers = categories[name].GetOffersAboveDuration(duration);

        return string.Join(Environment.NewLine, offers.Select(a => a.ToString()));
    }
    public string GetOffersWithTicketPrice(List<string> args)
    {
        string name = args[0];
        List<EventOffer> offers = categories[name].GetOffersWithTicketPrice();
        return string.Join(Environment.NewLine, offers.Select(a => a.ToString()));
    }
}

