using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceTask2.Folder
{
    internal class Dog:Animal
    {
        public string Breed {  get; set; }
        public Dog( string breed)
        {
           Breed = breed; 
        }
       
        
    }
}
