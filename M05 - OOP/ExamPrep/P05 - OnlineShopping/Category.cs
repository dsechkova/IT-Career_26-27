using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public class Category
{
    private string title;
    private List<Product> products;
    public Category(string title)
    {
        this.Title = title;
        this.products = new List<Product>();
    }
    public string Title
    {
        get { return this.title; }
        set
        {
            if (value.Length < 3 || value.Length > 50)
            {
                throw new ArgumentException($"Category title should be between 3 and 50 characters!");
            }
            title = value;
        }
    }
    public void AddProduct(Product product)
    {
        this.products.Add(product);
    }

    public double MinPrice()
    {
        if (products.Count == 0)
        {
            return 0;
        }
        return products.Min(x => x.Price);
    }


    public List<Product> GetProductsInRange(double from, double to)
    {
        return products
            .Where(x => x.Price >= from && x.Price <= to)
            .OrderBy(x => x.Title)
            .ToList();
    }

    public List<Product> GetProductsExpensiveToCheap()
    {
        return products
            .OrderByDescending(x => x.Price)
            .ToList();
    }

    public List<Product> GetProductsCheapToExpensive()
    {
        return products
            .OrderBy(x => x.Price)
            .ToList();
    }

    public override string ToString()
    {

        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"Category: {Title}");
        sb.AppendLine($"Total Products: {products.Count}");
        return sb.ToString().TrimEnd();

    }
}
