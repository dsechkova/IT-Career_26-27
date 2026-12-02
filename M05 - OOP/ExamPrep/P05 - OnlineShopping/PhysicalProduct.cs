using System;
using System.Collections.Generic;
using System.Text;


public class PhysicalProduct : Product
{
    private double quantity;
    public PhysicalProduct(string title, double price, double quantity) 
        : base(title, price)
    {
        this.Quantity = quantity;
    }

    public double Quantity { get; private set; }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(base.ToString());
        sb.AppendLine($"Quantity: {this.Quantity:f2}");
        return sb.ToString().TrimEnd();
    }
}

