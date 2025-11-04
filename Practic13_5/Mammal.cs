using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_5
{
    internal class Mammal : Animal
    {
        private string furType;
        private int pregnantDuration;

        public string FurType { get; set; }
        public int PregnantDuration
        {
            get { return pregnantDuration; }
            set
            {
                if (value > 0) { pregnantDuration = value; }
                else { pregnantDuration = 0; }
            }
        }

        public Mammal(string type, int age, string environment, string ration, string furType, int pregnantDuration) : base (type, age, environment, ration) { 
            this.FurType = furType;
            this.PregnantDuration = pregnantDuration;
        }
    }
}
