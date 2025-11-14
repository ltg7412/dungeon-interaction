using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Interface
{
    internal class Cat : Animal
    {
        internal Cat(string name) : base(name)
        {
            //interactions.Add(new PetCatInteraction(this));
        }
        internal override void Talk()
        {
            Console.WriteLine($"meow I'm a cat named {Name}");
        }
    }
}
