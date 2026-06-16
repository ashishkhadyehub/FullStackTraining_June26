using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpBasics
{
    internal class Dog : Animal
    {
        public override void animalSound()
        {
            Console.WriteLine("The animal makes a sound - Dog.mp3");
        }
    }
}
