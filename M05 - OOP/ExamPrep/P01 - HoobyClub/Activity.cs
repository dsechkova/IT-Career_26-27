using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public abstract class Activity
{
    private string title;

    public string Title
    {
        get { return title; }
        private set
        {
            if (value.Length < 3 || value.Length > 54)
                throw new ArgumentException("Title should be between 3 and 54 characters!");
            title = value;
        }
    }

    private int duration;

    public int Duration
    {
        get { return duration; }
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Duration should be positive!");
            duration = value;
        }
    }

    private int level;

    public int Level
    {
        get { return level; }
        private set
        {
            if (value < 1 || value > 12)
                throw new ArgumentException("Level should be between 1 and 12!");
            level = value;
        }
    }

    private int intensity;

    public int Intensity
    {
        get { return intensity; }
        private set
        {
            if (value < 1 || value > 3)
                throw new ArgumentException("Intensity should be between 1 and 3!");
            intensity = value;
        }
    }

    private string leader;

    public string Leader
    {
        get { return leader; }
        private set
        {
            if (value.Length < 3 || value.Length > 54)
                throw new ArgumentException("Leader should be between 3 and 54 characters!");
            leader = value;
        }
    }

    private List<int> ratings;

    protected Activity(string title, int duration, int level, int intensity, string leader)
    {

        Title = title;
        Duration = duration;
        Level = level;
        Intensity = intensity;
        Leader = leader;
        ratings = new List<int>();
    }

    public void AddRating(int rate)
    {
        ratings.Add(rate);
    }

    public double Rating
    {
        get
        {
            if (ratings.Count == 0)
                return 0;

            return ratings.Average();
        }
    }

    public override string ToString()
    {
        return string.Format($"Title: {Title} for level {Level} ({Duration} mins.) - intensity {Intensity} led by {Leader} (Rating: {Rating:f2} / 5)",
            Title, Level, Duration, Intensity, Leader, Rating);

    }
}