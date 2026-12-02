using System;
using System.Collections.Generic;
using System.Text;


public class OnlineProduct : Product
{
    private string downloadUrl;
    public OnlineProduct(string title, double price, string downloadUrl) 
        : base(title, price)
    {
        this.DownloadURL = downloadUrl;
    }

    public string DownloadURL { get; private set; }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(base.ToString());
        sb.AppendLine($"Download: {this.DownloadURL}");
        return sb.ToString().TrimEnd();
    }
}

