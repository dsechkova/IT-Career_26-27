using System;
using System.Collections.Generic;
using System.Text;


    public class VirtualEventOffer : EventOffer
    {
        
        public VirtualEventOffer(string eventTitle, string organizer, double ticketPrice, int durationHours, bool fullyVirtual) 
            : base(eventTitle, organizer, ticketPrice, durationHours)
        {
            this.FullyVirtual = fullyVirtual;
        }

        public bool FullyVirtual { get; private set; }

        public override string ToString()
        {
            string status = this.FullyVirtual ? "yes" : "no";
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(base.ToString());
            sb.AppendLine($"Fully Virtual: {status}");
            return sb.ToString().TrimEnd();

        }
    }

