using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_5
{
    internal class Reptile : Animal
    {
        private string skinType;
        private double environmetTemperature;
        public double EnvironmetTemperature
        {
            get { return environmetTemperature; }
            set
            {
                if (value > 0) { environmetTemperature = value; }
                else { environmetTemperature = 0; }
            }
        }
        public string SkinType { get; set; }

        public Reptile(string type, int age, string environment, string ration, double environmetTemperature, string skinType) : base(type, age, environment, ration)
        {
            this.SkinType = skinType;
            this.EnvironmetTemperature = environmetTemperature;
        }
    }
}
