using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Champion_Roleplaying_Project
{
    public class Power
    {
        //this class should contain all the information about a power including
        //name, description, damage type, damage amount, range, area of effect, duration, cooldown, resource cost,
        //and any special effects or conditions associated with the power.
        public string name;
        public string description;
        public string PowerType;//not sure about this: should it be a class or a string name...?
        public int BaseCost;
        public int ActivPointCost;
        public int CharacterPointCost;
        public List<Advantages> advantages = new List<Advantages>();
        public List<Limitation> limitations = new List<Limitation>();
        public Power(string name, string description, string PowerType, int BaseCost)
        {
            this.name = name;
            this.description = description;
            this.PowerType = PowerType;
            this.BaseCost = BaseCost;
        }

    }
}
