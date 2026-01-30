using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Champion_Roleplaying_Project
{
    public class Advantages
    {
        //this class should contain all the information about advantages a character can have related to the power class
        public string name;
        public string description;
        public double costMultiplier;
        public Advantages(string name, string description, double costMultiplier)
        {
            this.name = name;
            this.description = description;
            this.costMultiplier = costMultiplier;
        }
    }
}
