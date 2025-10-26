using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceTask2.Folder
{
    internal class Animal
    {
        public string Name { get; set; }
        public int _age;
        public int Age
        {
            get => _age;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Age cannot be negative");
                    _age = 0;
                }
                else
                    _age = value;
            }
        }
        public string Sound { get; set; }
        

        public  static void GetInfo(Animal animal)
        {
            Console.WriteLine($"Name:{animal.Name} Age:{animal.Age}  Sound:{animal.Sound}  ");
        }
        
    }
}
