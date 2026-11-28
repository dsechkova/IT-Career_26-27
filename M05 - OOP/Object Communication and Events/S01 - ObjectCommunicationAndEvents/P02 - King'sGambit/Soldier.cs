using System;
using System.Collections.Generic;
using System.Text;

namespace P02___King_sGambit
{
    public abstract class Soldier
    {
        protected Soldier(string name)
        {
            Name = name;
        }

        public string Name { get; private set; }

        public abstract void KingUnderAttack(object sender, EventArgs e);
       
    }
}
