using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceTask2.Folder
{
    internal class Bird:Animal
    {
        public string WingthLength { get; set; }

        public Bird(string wingthLength)
        {
            WingthLength = wingthLength;
        }

        
    }
}
