using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Champion_Roleplaying_Project
{
    public class Talents
    {
        //this class should contain all the information about talents a character has
        public string name;
        public string description;
        public int pointCost;//how many character points the talent is worth
        public Talents(string name, string description)
        {
            this.name = name;
            this.description = description;
        }
    }
}
