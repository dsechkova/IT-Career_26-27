using System;
using System.Collections.Generic;
using System.Text;

public abstract class Song
{
    private string title;
    private int duration;
    private string artist;
    private string genre;

    protected Song(string title, int duration, string artist, string genre)
    {
        this.Title = title;
        this.Duration = duration;
        this.Artist = artist;
        this.Genre = genre;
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
    public int Duration
    {
        get { return this.duration; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException($"Duration should be positive!");
            }
            duration = value;
        }
    }
    public string Artist
    {
        get { return this.artist; }
        private set
        {
            if (value.Length < 3 || value.Length > 50)
            {
                throw new ArgumentException($"Artist name should be between 3 and 50 characters!");
            }
            artist = value;
        }
    }
    public string Genre { get; private set; }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Title: {this.Title}");
        sb.AppendLine($"Duration: {this.Duration} seconds");
        sb.AppendLine($"Artist: {this.Artist}");
        return sb.ToString().TrimEnd();
    }
}
