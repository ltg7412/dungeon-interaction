using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Interface
{
    internal class TalkToAnimalInteraction : Interaction
    {
        private Animal animal;
        internal TalkToAnimalInteraction(Animal animal) : base("Talk")
        {
            this.animal = animal;
        }

        internal override void Interact()
        {
            animal.Talk();
        }
    }
}
