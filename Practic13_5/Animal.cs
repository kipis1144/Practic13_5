using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic13_5
{
    internal class Animal
    {
        private string type;
        private int age;
        private string environment;
        private string ration;

        public string Type { get; set; }
        public int Age {
            get { return age; }
            set {
                if (value > 0) { age = value; }
                else { age = 0; }
            }
        }
        public string Environment { get; set; }
        public string Ration { get; set; }

        public Animal(string type, int age, string environment, string ration) {
            this.Type = type;
            this.Age = age;
            this.Environment = environment;
            this.ration = ration;
        }
    }
}
