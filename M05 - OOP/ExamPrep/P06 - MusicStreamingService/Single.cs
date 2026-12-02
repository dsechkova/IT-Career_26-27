using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;


public class Single : Song
{
    private DateTime releaseDate;
    public Single(string title, int duration, string artist, string releaseDate, string genre) 
        : base(title, duration, artist, genre)
    {
        this.ReleaseDate = DateTime.ParseExact(releaseDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
    }

    public DateTime ReleaseDate { get; private set; }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(base.ToString());
        sb.AppendLine($"Release Date: {this.ReleaseDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}");
        return sb.ToString().TrimEnd();
    }
}

