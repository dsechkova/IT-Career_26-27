using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public class Category
{
    private string name;
    private List<JobOffer> offers;

    public Category(string name)
    {
        this.Name = name;
        this.offers = new List<JobOffer>();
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

    public void AddJobOffer(JobOffer offer)
    {
        offers.Add(offer);
    }

    public double AverageSalary()
    {
        if (offers.Count == 0)
        {
            return 0;
        }
        return offers.Average(x => x.Salary);
    }

    public List<JobOffer> GetOffersAboveSalary(double salary)
    {
        return offers
            .Where(a => a.Salary >= salary)
            .OrderByDescending(a => a.Salary)
            .ToList();
    }

    public List<JobOffer> GetOffersWithoutSalary()
    {
        return offers
             .Where(a => a.Salary == 0)
              .OrderBy(a => a.Company)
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

