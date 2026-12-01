using System;
using System.Collections.Generic;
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

    public string AddJobOffer(List<string> args)
    {
        string name = args[0];
        string jobTitle = args[1];
        string company = args[2];
        double salary = double.Parse(args[3]);
        string type = args[4];

        JobOffer offer = null;

        if (type == "onsite")
        {
            string city = args[5];
            offer = new OnSiteJobOffer(jobTitle, company, salary, city);
        }
        else if (type == "remote")
        {
            bool fullyRemote = bool.Parse(args[5]);
            offer = new RemoteJobOffer(jobTitle, company, salary, fullyRemote);
        }

        categories[name].AddJobOffer(offer);
        return ($"Created JobOffer {jobTitle} in Category {name}!");
    }
    public string GetAverageSalary(List<string> args)
    {
        string name = args[0];

        double averagePrice = categories[name].AverageSalary();
        return ($"The average salary is: {averagePrice:f2} BGN");
    }
    public string GetOffersAboveSalary(List<string> args)
    {
        string name = args[0];
        double salary = double.Parse(args[1]);

        List<JobOffer> offers = categories[name].GetOffersAboveSalary(salary);

        return string.Join(Environment.NewLine, offers.Select(a => a.ToString()));
    }
    public string GetOffersWithoutSalary(List<string> args)
    {
        string name = args[0];
        List<JobOffer> offers = categories[name].GetOffersWithoutSalary();
        return string.Join(Environment.NewLine, offers.Select(a => a.ToString()));
    }
}
