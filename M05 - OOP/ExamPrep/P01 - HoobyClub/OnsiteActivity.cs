using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class OnsiteActivity : Activity
{
    private string location;

    public OnsiteActivity(string title, int duration, int level, int intensity, string leader, string location)
        : base(title, duration, level, intensity, leader)
    {
        Location = location;
    }

    public string Location { get; private set; }

    public override string ToString()
    {
        return $"{base.ToString()} @ Onsite: {Location}";

    }
}
