using System;
using System.Collections.Generic;
using System.Text;
public class RemoteJobOffer : JobOffer
{
    private bool fullyRemote;
    public RemoteJobOffer(string jobTitle, string company, double salary, bool fullyRemote)
        : base(jobTitle, company, salary)
    {
        this.FullyRemote = fullyRemote;
    }

    public bool FullyRemote { get; set; }

    public override string ToString()
    {
        string status = this.FullyRemote ? "yes" : "no";
        StringBuilder sb = new StringBuilder();

        sb.AppendLine(base.ToString());
        sb.AppendLine($"Fully Remote: {status}");
        return sb.ToString().TrimEnd();

    }
}
