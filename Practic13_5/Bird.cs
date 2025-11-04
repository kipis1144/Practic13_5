using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_5
{
    internal class Bird : Animal
    {
        private double wingspan;
        private string nestingType;

        public double Wingspan
        {
            get { return wingspan; }
            set
            {
                if (value > 0) { wingspan = value; }
                else { wingspan = 0; }
            }
        }
        public string NestingType { get; set; }

        public Bird(string type, int age, string environment, string ration, double wingspan, string nestingType) : base(type, age, environment, ration)
        {
            this.Wingspan = wingspan;
            this.NestingType = nestingType;
        }
    }
}
