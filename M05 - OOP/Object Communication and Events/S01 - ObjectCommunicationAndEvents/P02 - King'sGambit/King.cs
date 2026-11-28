using System;
using System.Collections.Generic;
using System.Text;

namespace P02___King_sGambit
{
    public class King
    {
        public King(string name)
        {
            Name = name;
        }

        public string Name { get; private set; }

        public event EventHandler UnderAttack;

        public void OnAttack()
        {
            Console.WriteLine($"King {this.Name} is under attack!");

            UnderAttack?.Invoke(this, EventArgs.Empty);
        }
    }
}
