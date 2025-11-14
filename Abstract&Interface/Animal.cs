using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Interface
{
    internal abstract class Animal : InteractableObject
    {
        internal Animal(string name) : base(name)
        {
            interactions.Add(new TalkToAnimalInteraction(this));
        }
        internal abstract void Talk();
    }
}
