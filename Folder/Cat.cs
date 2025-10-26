using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceTask2.Folder
{
    internal class Cat:Animal
    {
        public string Color {  get; set; }

        public Cat( string color)
        {
            Color = color;
        }
        
    }
}
