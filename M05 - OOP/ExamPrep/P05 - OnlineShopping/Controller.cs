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
        string categoryTitle = args[0];


        Category category1 = new Category(categoryTitle);
        categories.Add(categoryTitle, category1);

        return $"Created Category {categoryTitle}!";
    }
    public string AddProductToCategory(List<string> args)
    {
        string categoryTitle = args[0];
        string productTitle = args[1];
        double price = double.Parse(args[2]);
        string type = args[3];

        Product product = null;

        if (type == "physical")
        {
            double price1 = double.Parse(args[4]);
            product = new PhysicalProduct(productTitle, price, price1);
        }
        else if (type == "online")
        {
            string downloadUrl = args[4];
            product = new OnlineProduct(productTitle, price, downloadUrl);
        }

        categories[categoryTitle].AddProduct(product);
        return ($"Added product {productTitle} to Category {categoryTitle}!");
    }
    public string GetMinPrice(List<string> args)
    {
        string categoryTitle = args[0];

        double price = categories[categoryTitle].MinPrice();
        return ($"Min price in {categoryTitle} is {price:F2} EUR");
    }
    public string GetProductsInRange(List<string> args)
    {
        string categoryTitle = args[0];
        double from = double.Parse(args[1]);
        double to = double.Parse(args[2]);

        var products = categories[categoryTitle].GetProductsInRange(from, to);
        return string.Join(Environment.NewLine, products.Select(p => p.ToString()));
    }
    public string GetProductsExpensiveToCheap(List<string> args)
    {
        string categoryTitle = args[0];

        var products = categories[categoryTitle].GetProductsExpensiveToCheap();
        return string.Join(Environment.NewLine, products.Select(p => p.ToString()));
    }
    public string GetProductsCheapToExpensive(List<string> args)
    {
        string categoryTitle = args[0];

        var products = categories[categoryTitle].GetProductsCheapToExpensive();
        return string.Join(Environment.NewLine, products.Select(p => p.ToString()));
    }
}

