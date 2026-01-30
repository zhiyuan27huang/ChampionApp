using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Champion_Roleplaying_Project
{
    public class Limitation
    {
        //this class should contain all the information about limitations a power have related to the power class
        public string name;
        public string description;
        public double ReductionMultiplier;
        public Limitation(string name, string description, double ReductionMultiplier)
        {
            this.name = name;
            this.description = description;
            this.ReductionMultiplier = ReductionMultiplier;
        }
    }
}
