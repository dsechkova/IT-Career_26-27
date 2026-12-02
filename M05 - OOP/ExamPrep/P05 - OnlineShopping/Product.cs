using System;
using System.Collections.Generic;
using System.Text;


public abstract class Product
{
    private string title;
    private double price;

    protected Product(string title, double price)
    {
        this.Title = title;
        this.Price = price;
    }

    public string Title
    {
        get { return this.title; }
        private set
        {
            if (value.Length < 2 || value.Length > 100)
            {
                throw new ArgumentException($"Title should be between 2 and 100 characters!");
            }
            title = value;
        }
    }
    public double Price
    {
        get { return this.price; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException($"Price should be positive!");
            }
            price = value;
        }
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Title: {this.Title}");
        sb.AppendLine($"Price: {this.Price:f2} EUR");
        return sb.ToString().TrimEnd();
    }
}
