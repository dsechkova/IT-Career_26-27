using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class OnlineActivity : Activity
{
    private string platform;

    public string Platform { get; private set; }


    public OnlineActivity(string title, int duration, int level, int intensity, string leader, string platform)
        : base(title, duration, level, intensity, leader)
    {

        if (platform.Length < 3 || platform.Length > 30)
            throw new ArgumentException("Platform should be between 3 and 30 characters!");
        Platform = platform;
    }

    public override string ToString()
    {
        return base.ToString() + "Title: {Title} for level {Level} ({Duration} mins.) - intensity {Intensity} led by {Leader} (Rating: {Rating} / 5) @ " +
            $"Online: {Platform}";

    }
}
