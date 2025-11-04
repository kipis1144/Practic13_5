using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_5
{
    internal class Fish : Animal
    {
        private string scalesType;
        private double habitatDepth;
        public double HabitatDepth
        {
            get { return habitatDepth; }
            set
            {
                if (value > 0) { habitatDepth = value; }
                else { habitatDepth = 0; }
            }
        }
        public string ScalesType { get; set; }

        public Fish(string type, int age, string environment, string ration, double habitatDepth, string scalesType) : base(type, age, environment, ration)
        {
            this.ScalesType = scalesType;
            this.HabitatDepth = habitatDepth;
        }
    }
}
